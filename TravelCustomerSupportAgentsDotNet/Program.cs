using System;
using System.ComponentModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

[Description("Get the information for a given booking.")]
static string GetBookingDetails([Description("The ID of the booking to retrieve details for.")] string bookingId)
    => $"The booking details for {bookingId} are as follows: BookingId {bookingId}, Destination: Paris, Dates: 2024-07-01 to 2024-07-10, Accommodation: Hotel Luxe.";


var endpoint = "https://testmediumazureopenai.openai.azure.com";
var deployment = "gpt-5-mini";

AzureOpenAIClient client = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureCliCredential());

var chatCompletionClient = client.GetChatClient(deployment);

AIAgent agent = chatCompletionClient.CreateAIAgent(
    instructions: "You are customer support agent specialized in travel and tourism. Assist customers with their travel-related inquiries, bookings, and provide recommendations for destinations, accommodations, and activities",
    name: "John",
    tools: [AIFunctionFactory.Create(GetBookingDetails)]);

Console.WriteLine("Travel Customer Support Agent - John");
Console.WriteLine("=====================================");
Console.WriteLine("Hello! I'm John, your travel support agent. How can I help you today?");
Console.WriteLine("Type 'exit()' to end the conversation.");
Console.WriteLine();

string userInput;
AgentThread thread = agent.GetNewThread();

do
{
    Console.Write("You: ");
    userInput = Console.ReadLine() ?? string.Empty;

    if (userInput.Equals("exit()", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("\nThank you for using our travel support service. Have a great day!");
        break;
    }

    if (!string.IsNullOrWhiteSpace(userInput))
    {
        try
        {

            AgentRunResponse response = await agent.RunAsync(userInput, thread);
            Console.WriteLine($"John: {response.Text}");
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine();
        }
    }
} while (true);