import asyncio
from agent_framework.azure import AzureOpenAIChatClient
from azure.identity import AzureCliCredential
from agent_framework_devui import serve
from openai import AzureOpenAI
from typing import Annotated
from pydantic import Field


endpoint = "https://<REPLACE>.openai.azure.com"
model_name = "gpt-5-mini"
deployment = "gpt-5-mini"
subscription_key = "<REPLACE_WITH_YOUR_KEY>"

def get_booking_info(
    booking_id: Annotated[str, Field(description="The ID of the booking to retrieve information for.")],
) -> str:
    """Get the information for a given booking."""
    return f"The information for booking ID {booking_id} is as follows: [details]."


agent = AzureOpenAIChatClient(
    api_key=subscription_key, 
    endpoint=endpoint,
    deployment_name=deployment).create_agent(
    instructions="You are customer support agent specialized in travel and tourism. Assist customers with their travel-related inquiries, bookings, and provide recommendations for destinations, accommodations, and activities.",
    name="Customer Support Agent",
    tools=[get_booking_info]
)

if __name__ == "__main__":
    serve(entities=[agent], port=8090, auto_open=True)



