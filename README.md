# Microsoft AI Framework - Travel Customer Support Agents

This repository contains two implementations of Travel Customer Support Agents built using Microsoft's AI Framework and Azure OpenAI services. The agents are designed to assist customers with travel-related inquiries, bookings, and provide recommendations for destinations, accommodations, and activities.

## 🏗️ Projects Overview

### 1. TravelCustomerSupportAgent (Python)
A Python-based travel support agent using the Microsoft Agent Framework with an interactive web UI.

**Features:**
- Interactive web interface using `agent_framework_devui`
- Booking information retrieval functionality
- Azure OpenAI integration
- Jupyter Notebook for experimentation

**Tech Stack:**
- Python
- Microsoft Agent Framework
- Azure OpenAI
- Pydantic for data validation

### 2. TravelCustomerSupportAgentsDotNet (C#)
A console-based travel support agent built with .NET 9 and Microsoft Agents AI framework.

**Features:**
- Console-based chat interface
- Booking details retrieval
- Azure CLI authentication
- Named agent "John" for personalized support

**Tech Stack:**
- .NET 9
- Microsoft.Agents.AI
- Azure.AI.OpenAI
- Azure.Identity

## 🚀 Getting Started

### Prerequisites
- Azure OpenAI service endpoint and API key
- Azure CLI (for authentication)
- Python 3.8+ (for Python project)
- .NET 9 SDK (for C# project)

### Python Setup

1. Navigate to the Python project directory:
   ```bash
   cd TravelCustomerSupportAgent
   ```

2. Install required packages:
   ```bash
   pip install agent-framework agent_framework_devui azure-identity pydantic
   ```

3. Update the Azure OpenAI configuration in `TravelAgent.py`:
   - Set your `endpoint`
   - Set your `subscription_key`
   - Update `model_name` and `deployment` as needed

4. Run the agent:
   ```bash
   python TravelAgent.py
   ```
   The web UI will open automatically at `http://localhost:8090`

### .NET Setup

1. Navigate to the .NET project directory:
   ```bash
   cd TravelCustomerSupportAgentsDotNet
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Update the Azure OpenAI configuration in `Program.cs`:
   - Set your `endpoint`
   - Update `deployment` name as needed

4. Ensure you're authenticated with Azure CLI:
   ```bash
   az login
   ```

5. Run the application:
   ```bash
   dotnet run
   ```

## 🔧 Configuration

### Azure OpenAI Setup
Both projects require an Azure OpenAI service instance with:
- GPT model deployment (configured for "gpt-5-mini" by default)
- Appropriate API access and permissions

### Authentication
- **Python**: Uses API key authentication
- **.NET**: Uses Azure CLI credential authentication

## 📋 Available Functions

Both agents include the following capabilities:

### `GetBookingInfo` / `GetBookingDetails`
Retrieves booking information for a given booking ID.

**Parameters:**
- `bookingId` (string): The ID of the booking to retrieve information for

**Example Usage:**
- "Can you show me details for booking ABC123?"
- "What are the details of my booking XYZ789?"

## 🎮 Usage Examples

### Python Agent (Web UI)
1. Start the agent using `python TravelAgent.py`
2. Open the web interface at `http://localhost:8090`
3. Chat with the agent about travel-related queries

### .NET Agent (Console)
1. Run `dotnet run` in the project directory
2. Type your questions in the console
3. Type `exit()` to end the conversation

**Sample Conversations:**
```
You: Can you help me with booking ABC123?
John: I'll retrieve the details for booking ABC123...

You: What destinations do you recommend for summer vacation?
John: Based on the summer season, I'd recommend...

You: exit()
Thank you for using our travel support service. Have a great day!
```

## 📁 Project Structure

```
MicrosoftAIFramework/
├── README.md
├── TravelCustomerSupportAgent/          # Python Implementation
│   └── TravelAgent.py                  # Main Python agent application
└── TravelCustomerSupportAgentsDotNet/   # .NET Implementation
    ├── Program.cs                      # Main C# application
    ├── TravelCustomerSupportAgentsDotNet.csproj
    ├── TravelCustomerSupportAgentsDotNet.sln
```

## 🛠️ Development

### Adding New Functions
To extend the agents with additional functionality:

**Python:**
1. Define new functions in `TravelAgent.py`
2. Add them to the `tools` list when creating the agent
3. Use proper type annotations and Pydantic Field descriptions

**C#:**
1. Define new static methods with `[Description]` attributes
2. Add them to the `tools` array using `AIFunctionFactory.Create()`
3. Ensure proper parameter descriptions for better agent understanding

### Debugging
- **Python**: Use the Jupyter notebook (`TravelAgent.ipynb`) for interactive development
- **.NET**: Use Visual Studio or VS Code with C# extension for debugging

## 🔐 Security Notes

⚠️ **Important**: The current code contains hardcoded API keys for demonstration purposes. For production use:
- Store sensitive credentials in environment variables
- Use Azure Key Vault for production deployments
- Implement proper authentication and authorization

## 📝 License

This project is for educational and demonstration purposes. Please ensure compliance with Microsoft's terms of service for Azure OpenAI.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test both implementations
5. Submit a pull request

---

**Happy coding!** 🚀