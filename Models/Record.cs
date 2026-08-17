namespace RecordApi.Models;

public record Record(
    int Id,
    string Name, 
    string Category, 
    string Status, 
    string Description
);
