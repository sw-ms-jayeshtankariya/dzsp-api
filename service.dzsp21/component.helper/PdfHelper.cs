using component.helper.Interface;
using SelectPdf;

namespace component.helper
{
    public class PdfHelper : IPdfHelper
    {
        public void Convert(string html, string savePath)
        {
            // read parameters from the webpage
            HtmlToPdf converter = new HtmlToPdf();
            converter.Options.PdfPageSize = PdfPageSize.Letter;
            //converter.Options.PdfStandard= PdfStandard.
            converter.Options.PdfPageOrientation = PdfPageOrientation.Landscape;
            //converter.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
            //converter.Options.AutoFitWidth= HtmlToPdfPageFitMode.AutoFit;
            converter.Options.MarginTop = 27;
            converter.Options.MarginRight = 27;
            converter.Options.MarginLeft = 27;
            converter.Options.MarginBottom = 27;
            // convert the url to pdf
            PdfDocument doc = converter.ConvertHtmlString(html);

            // save pdf document
            doc.Save(savePath);

            // close pdf document
            doc.Close();
        }
    }
}
