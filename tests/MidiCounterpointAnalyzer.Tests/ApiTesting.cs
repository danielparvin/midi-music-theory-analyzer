using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MidiMusicTheoryAnalyzer.Tests
{
    /// <summary>
    /// What the API tests of every kind of analysis share.
    /// </summary>
    internal static class ApiTesting
    {
        public static async Task<HttpResponseMessage> UploadAsync(this HttpClient Client, string Url, string Filename, byte[] Content)
        {
            var fileContent = new ByteArrayContent(Content);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            var form = new MultipartFormDataContent { { fileContent, "file", Filename } };
            return await Client.PostAsync(Url, form);
        }

        public static async Task<T> ReadAsAsync<T>(this HttpResponseMessage Response)
        {
            Assert.Equal(HttpStatusCode.OK, Response.StatusCode);
            return (await Response.Content.ReadFromJsonAsync<T>())!;
        }

        public static async Task AssertProblemAsync(this HttpResponseMessage Response, HttpStatusCode Status, string Detail)
        {
            Assert.Equal(Status, Response.StatusCode);
            var problem = await Response.Content.ReadFromJsonAsync<ProblemDetails>();
            Assert.Equal(Detail, problem?.Detail);
        }

        public static byte[] Zip(params (string Name, byte[] Content)[] Entries)
        {
            using var buffer = new MemoryStream();
            using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create))
            {
                foreach (var (name, content) in Entries)
                {
                    using var stream = archive.CreateEntry(name).Open();
                    stream.Write(content);
                }
            }

            return buffer.ToArray();
        }
    }
}
