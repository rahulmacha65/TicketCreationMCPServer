using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace TicketCreationMCPServer
{
    [McpServerToolType]
    public class PlaneTools
    {
        [McpServerTool,Description("Gets all work items statuses and the state id returned can be used in other tools such as creating work items.")]
        public static async Task<string> GetAllWorkItemsStatuses(PlaneApiService planeApiService)
        {
            var statuses = await planeApiService.GetProjectStatesAsync();
            return JsonSerializer.Serialize(statuses);
        }

        [McpServerTool, Description("Creates a work item in Plane, in the given state.")]
        public static async Task<string> CreateWorkItem(PlaneApiService planeApiService, 
           [Description("The title of the work item.")] string title, 
           [Description("Description of the work item conatines information about the work item implementation.")] string description, 
           [Description("The state of status id of the work item, can be derived from GetAllWorkItemsStatuses tool.")] string stateId)
        {
            var result = await planeApiService.CreateTicketAsync(title, description, stateId);
            return result;
        }
    }
}
