using System;
using System.Threading.Tasks;
using Microsoft.CognitiveServices.Speech;

namespace AzureSpeechToTextDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Azure Speech-to-Text Demo");

            // Replace with your Azure Speech resource key and region
            string subscriptionKey = "";
            string region = "";

            var config = SpeechConfig.FromSubscription(subscriptionKey, region);
            config.SpeechRecognitionLanguage = "en-US";

            using var recognizer = new SpeechRecognizer(config);

            recognizer.Recognizing += (s, e) =>
            {
                Console.WriteLine($"Recognizing: {e.Result.Text}");
            };

            recognizer.Recognized += (s, e) =>
            {
                if (e.Result.Reason == ResultReason.RecognizedSpeech)
                {
                    Console.WriteLine($"Recognized: {e.Result.Text}");
                }
                else if (e.Result.Reason == ResultReason.NoMatch)
                {
                    Console.WriteLine("No speech could be recognized.");
                }
            };

            recognizer.Canceled += (s, e) =>
            {
                Console.WriteLine($"Canceled: Reason={e.Reason}");
                if (e.Reason == CancellationReason.Error)
                {
                    Console.WriteLine($"ErrorCode={e.ErrorCode}");
                    Console.WriteLine($"ErrorDetails={e.ErrorDetails}");
                }
            };

            recognizer.SessionStopped += (s, e) =>
            {
                Console.WriteLine("Session stopped.");
            };

            Console.WriteLine("Speak into your microphone...");
            await recognizer.StartContinuousRecognitionAsync().ConfigureAwait(false);

            Console.WriteLine("Press any key to stop...");
            Console.ReadKey();

            await recognizer.StopContinuousRecognitionAsync().ConfigureAwait(false);
        }
    }
}
