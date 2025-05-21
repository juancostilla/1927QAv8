using System;
using System.IO;
using System.Net;

namespace ITPI.JSTranscriptPDFReader
{
    class Program
    {
        static void Main(string[] args)
        {
            string prefix = "http://localhost:9000/";
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add(prefix);
            
            try
            {
                listener.Start();
                Console.WriteLine($"ITPI JSTranscript PDF Reader is running at {prefix}");
                Console.WriteLine("Press any key to exit...");

                // Handle requests in a separate thread
                System.Threading.Thread listenerThread = new System.Threading.Thread(() =>
                {
                    while (listener.IsListening)
                    {
                        try
                        {
                            HttpListenerContext context = listener.GetContext();
                            HttpListenerResponse response = context.Response;

                            string responseString = "<html><body>" +
                                "<h1>ITPI JSTranscript PDF Reader</h1>" +
                                "<p>Welcome to the PDF Reader application!</p>" +
                                "</body></html>";

                            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
                            response.ContentLength64 = buffer.Length;
                            response.ContentType = "text/html";
                            Stream output = response.OutputStream;
                            output.Write(buffer, 0, buffer.Length);
                            output.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error handling request: {ex.Message}");
                        }
                    }
                });
                listenerThread.Start();

                Console.ReadKey();
                listener.Stop();
                listenerThread.Join();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting server: {ex.Message}");
            }
            finally
            {
                listener.Close();
            }
        }
    }
}
