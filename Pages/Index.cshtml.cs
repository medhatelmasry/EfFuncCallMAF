using EfFuncCallMAF.Plugins;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.AI;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IChatClient _chatClient;

    [BindProperty]
    public string? Reply { get; set; }

    public IndexModel(ILogger<IndexModel> logger, IChatClient chatClient)
    {
        _logger = logger;
        _chatClient = chatClient;
    }
    public void OnGet() { }
    // action method that receives prompt from the form
    public async Task<IActionResult> OnPostAsync(string prompt)
    {
        var response = await CallFunction(prompt);
        Reply = response;
        return Page();
    }

    private async Task<string> CallFunction(string question)
    {
        // Create tools from StudentPlugin methods
        var tools = new List<AITool> {
      AIFunctionFactory.Create(StudentPlugin.GetStudentDetails),
      AIFunctionFactory.Create(StudentPlugin.GetStudentsBySchool),
      AIFunctionFactory.Create(StudentPlugin.GetSchoolWithMostOrLeastStudents),
      AIFunctionFactory.Create(StudentPlugin.GetStudentsInSchool),
    };

        // Create the AI agent with tools
        var agent = _chatClient.AsAIAgent(
          instructions: "You are a helpful assistant that can look up student information.",
          name: "StudentAgent",
          tools: tools
        );

        // Run streaming and collect the response
        string fullMessage = "";
        await foreach (var update in agent.RunStreamingAsync(question))
        {
            if (!string.IsNullOrEmpty(update.Text))
            {
                fullMessage += update.Text;
            }
        }
        return fullMessage;
    }
}