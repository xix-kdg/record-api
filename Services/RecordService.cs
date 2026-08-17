using RecordApi.Models;

namespace RecordApi.Services;

public class RecordService
{
    private readonly List<Record> _records;

    public RecordService()
    {
        _records = new List<Record>
        {
            // PROJECTS
            new Record(1, "Q3 Website Redesign", "Project", "In Progress", "Complete redesign of the company website with modern UI/UX"),
            new Record(2, "Annual Budget Review", "Project", "Planning", "Prepare and review budget allocation for next fiscal year"),
            new Record(3, "Cloud Infrastructure Migration", "Project", "In Progress", "Migrating legacy on-premise databases to AWS cloud services"),
            new Record(4, "Mobile App v2.0 Launch", "Project", "Planning", "Adding biometric authentication and real-time push notifications"),
            new Record(5, "ISO 27001 Security Audit", "Project", "Completed", "Annual compliance audit and vulnerability patch assessment"),

            // CUSTOMERS
            new Record(6, "Acme Corp", "Customer", "Active", "Long-term enterprise client with 10+ employees"),
            new Record(7, "Tech Innovations Inc", "Customer", "Inactive", "Former startup client, partnership ended in 2024"),
            new Record(8, "Apex Global Logistics", "Customer", "Active", "Tier-1 logistics client utilizing SaaS enterprise features"),
            new Record(9, "BrightPath Health", "Customer", "Active", "Healthcare provider using customs data pipeline integrations"),
            new Record(10, "Starlight Retail Group", "Customer", "Onboarding", "New retail customer completing initial system integration"),

            // EMPLOYEES
            new Record(11, "John Smith", "Employee", "Active", "Senior Software Engineer in the Development team"),
            new Record(12, "Sarah Connor", "Employee", "Active", "Lead UI/UX Designer managing product design systems"),
            new Record(13, "David Chen", "Employee", "Active", "Product Manager overseeing enterprise integration features"),
            new Record(14, "Emily Watson", "Employee", "On Leave", "DevOps Engineer managing CI/CD pipelines and infrastructure"),
            new Record(15, "Marcus Vance", "Employee", "Inactive", "Former Account Executive in the Sales department"),

            // TASKS
            new Record(16, "Fix Login Bug", "Task", "Completed", "Resolve authentication issue on mobile platform"),
            new Record(17, "Update API Documentation", "Task", "In Progress", "Document new REST v2 endpoints and authentication flows"),
            new Record(18, "Optimize Database Indexing", "Task", "To Do", "Improve query execution speed for high-volume customer logs"),
            new Record(19, "Setup Staging Environment", "Task", "In Progress", "Provision Kubernetes cluster for pre-release client testing"),
            new Record(20, "Design Onboarding Flow", "Task", "To Do", "Draft wireframes for new user sign-up and verification steps")
        };
    }

    public List<Record> GetAllRecords() => _records;

    public Record? GetRecordById(int id) => _records.FirstOrDefault(r => r.Id == id);

    public Record? UpdateRecord(int id, Record updatedRecord)
    {
        var index = _records.FindIndex(r => r.Id == id);
        if (index == -1) return null;

        var updated = updatedRecord with { Id = id };
        _records[index] = updated;
        return updated;
    }
}
