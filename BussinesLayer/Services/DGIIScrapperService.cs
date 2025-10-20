using PuppeteerSharp;
using System;
using System.Threading.Tasks;
using DataBase.Models;
using BussinesLayer.IServices;
using PuppeteerSharp.Input;

namespace BussinesLayer.Services
{
    public class DGIIScrapperService : IDGIIScrapperService
    {
        public async Task<Empresas> ConsultarPorRncAsync(string rnc)
        {

            await new BrowserFetcher().DownloadAsync();

            var launchOptions = new LaunchOptions
            {
                Headless = false, 
                DefaultViewport = null,
                Args = new[]
                {
                    "--no-sandbox",
                    "--disable-setuid-sandbox",
                    "--disable-blink-features=AutomationControlled",
                    "--disable-infobars"
                }
            };

            using var browser = await Puppeteer.LaunchAsync(launchOptions);
            using var page = await browser.NewPageAsync();

            await page.GoToAsync(
                "https://dgii.gov.do/herramientas/consultas/Paginas/RNC.aspx",
                WaitUntilNavigation.DOMContentLoaded
            );

            #region Espera de los iframe
            var iframeElement = await page.WaitForSelectorAsync("#MSOPageViewerWebPart_WebPartWPQ2");
            var frame = await iframeElement.ContentFrameAsync();

            if (frame == null)
                throw new Exception("No se pudo acceder a la DGII");

            //Esperar el campo del RNC 
            await frame.WaitForSelectorAsync("#cphMain_txtRNCCedula", new WaitForSelectorOptions { Visible = true });
            await frame.FocusAsync("#cphMain_txtRNCCedula");

            await frame.TypeAsync("#cphMain_txtRNCCedula", rnc, new TypeOptions { Delay = 100 });

            await frame.ClickAsync("#cphMain_btnBuscarPorRNC");

            //Esperar resultados
            await frame.WaitForSelectorAsync("#cphMain_dvDatosContribuyentes", new WaitForSelectorOptions
            {
                Visible = true,
                Timeout = 10000
            });
            #endregion

            async Task<string> SafeTextAsync(string selector)
            {
                try
                {
                    var value = await frame.EvaluateFunctionAsync<string>(
                        @"sel => {
                            const el = document.querySelector(sel);
                            return el ? el.innerText.trim() : '';
                        }", selector);
                    return value ?? string.Empty;
                }
                catch
                {
                    return string.Empty;
                }
            }

            string ValueOrNA(string value) => string.IsNullOrWhiteSpace(value) ? "N/A" : value;
            //Obtener datos
            var empresa = new Empresas
            {
                Rnc = rnc,
                NombreEmpresa = ValueOrNA(await SafeTextAsync("#cphMain_dvDatosContribuyentes tr:nth-child(2) td:nth-child(2)")),
                NombreComercial = ValueOrNA(await SafeTextAsync("#cphMain_dvDatosContribuyentes tr:nth-child(3) td:nth-child(2)")),
                Categoria = ValueOrNA(await SafeTextAsync("#cphMain_dvDatosContribuyentes tr:nth-child(4) td:nth-child(2)")),
                EsquemaPago = ValueOrNA(await SafeTextAsync("#cphMain_dvDatosContribuyentes tr:nth-child(5) td:nth-child(2)")),
                Estado = ValueOrNA(await SafeTextAsync("#cphMain_dvDatosContribuyentes tr:nth-child(6) td:nth-child(2)")),
                ActividadEconomica = ValueOrNA(await SafeTextAsync("#cphMain_dvDatosContribuyentes tr:nth-child(7) td:nth-child(2)")),
                RamaGubernamental = ValueOrNA(await SafeTextAsync("#cphMain_dvDatosContribuyentes tr:nth-child(8) td:nth-child(2)"))
            };


            return empresa;
        }
    }
}
