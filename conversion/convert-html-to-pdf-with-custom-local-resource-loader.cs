// Convert HTML to PDF with Custom Local Resource Loader
//
// Demonstrates converting an HTML file to PDF using Aspose.Pdf with
// HtmlLoadOptions.CustomLoaderOfExternalResources to load only local assets.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string htmlPath = "input.html";
        const string pdfPath = "output.pdf";

        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        // Set up HTML load options with the custom resource loader.
        HtmlLoadOptions loadOptions = new HtmlLoadOptions
        {
            CustomLoaderOfExternalResources = uri =>
            {
                // Obtain the stream for the requested resource.
                Stream? resourceStream = LocalResourceLoader(uri, htmlPath);
                if (resourceStream == null)
                    return null;

                // Convert the stream to a byte array because the API expects a byte[].
                using (resourceStream)
                using (var ms = new MemoryStream())
                {
                    resourceStream.CopyTo(ms);
                    return new LoadOptions.ResourceLoadingResult(ms.ToArray());
                }
            }
        };

        try
        {
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is Windows‑only.
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }

    // Custom loader that only permits local file system resources.
    private static Stream? LocalResourceLoader(string uri, string htmlPath)
    {
        // Reject remote URLs.
        if (uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return null;

        // Strip "file://" prefix if present.
        string path = uri;
        if (uri.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                path = new Uri(uri).LocalPath;
            }
            catch
            {
                return null;
            }
        }

        // Resolve relative paths against the HTML file's directory.
        if (!Path.IsPathRooted(path))
        {
            string baseDir = Path.GetDirectoryName(Path.GetFullPath(htmlPath))!;
            path = Path.Combine(baseDir, path);
        }

        // Ensure the resolved path stays within the HTML's directory tree.
        string fullPath = Path.GetFullPath(path);
        string htmlDir = Path.GetDirectoryName(Path.GetFullPath(htmlPath))!;
        if (!fullPath.StartsWith(htmlDir, StringComparison.OrdinalIgnoreCase))
            return null; // Outside allowed area.

        // Load the resource if it exists.
        return File.Exists(fullPath) ? File.OpenRead(fullPath) : null;
    }
}
