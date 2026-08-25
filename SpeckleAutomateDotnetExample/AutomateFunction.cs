using Speckle.Automate.Sdk;
using Speckle.Sdk.Models.Extensions;

public class AutomateFunction
{
  public async Task Run(
    IAutomationContext automationContext,
    FunctionInputs functionInputs
  )
  {
    Console.WriteLine("Starting execution");

    Console.WriteLine("Receiving version");
    var commitObject = await automationContext.ReceiveVersion();

    Console.WriteLine("Received version: " + commitObject);

   var objects = commitObject.Flatten();

int count = 0;

foreach (var obj in objects)
{
    count++;

    Console.WriteLine("--------------------------------");
    Console.WriteLine($"Type: {obj.speckle_type}");
    Console.WriteLine(obj.ToString());
}

automationContext.MarkRunSuccess(
    $"Found {count} objects in model"
);
