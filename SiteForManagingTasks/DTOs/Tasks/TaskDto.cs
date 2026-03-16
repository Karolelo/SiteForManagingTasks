using System.Text.Json.Serialization;
using SiteForManagingTasks.Models.Enums;

namespace SiteForManagingTasks.DTOs.Tasks;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(DeploymentTaskDto), typeDiscriminator: "deployment")]
[JsonDerivedType(typeof(ImplementationTaskDto), typeDiscriminator: "implementation")]
[JsonDerivedType(typeof(MaintenanceTaskDto), typeDiscriminator: "maintenance")]
public abstract class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } 
    public int Difficulty { get; set; }   
    public TaskType Type { get; set; }
    public bool IsAssigned { get; set; } 
}