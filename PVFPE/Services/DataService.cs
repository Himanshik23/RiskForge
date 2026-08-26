using Newtonsoft.Json;
using PVFPE.Models;

namespace PVFPE.Services;

public class DataService
{
    private readonly string _folder;
    private readonly string _projectsFile;
    private readonly string _resultsFile;
    private List<ProjectInput> _projects = new();
    private List<AnalysisResult> _results = new();

    public DataService()
    {
        _folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PVFPE");
        Directory.CreateDirectory(_folder);
        _projectsFile = Path.Combine(_folder, "projects.json");
        _resultsFile  = Path.Combine(_folder, "results.json");
        Load();
    }

    public List<ProjectInput> GetProjects() => _projects;
    public List<AnalysisResult> GetResults() => _results;

    public AnalysisResult? GetLatestResult(Guid projectId)
        => _results.Where(r => r.ProjectId == projectId).OrderByDescending(r => r.GeneratedAt).FirstOrDefault();

    public void SaveProject(ProjectInput p)
    {
        var ex = _projects.FirstOrDefault(x => x.Id == p.Id);
        if (ex != null) _projects[_projects.IndexOf(ex)] = p;
        else _projects.Add(p);
        Persist();
    }

    public void SaveResult(AnalysisResult r)
    {
        _results.RemoveAll(x => x.ProjectId == r.ProjectId);
        _results.Insert(0, r);
        PersistResults();
    }

    public void DeleteProject(Guid id)
    {
        _projects.RemoveAll(p => p.Id == id);
        _results.RemoveAll(r => r.ProjectId == id);
        Persist();
        PersistResults();
    }

    private void Load()
    {
        try
        {
            if (File.Exists(_projectsFile))
                _projects = JsonConvert.DeserializeObject<List<ProjectInput>>(File.ReadAllText(_projectsFile)) ?? new();
            if (File.Exists(_resultsFile))
                _results = JsonConvert.DeserializeObject<List<AnalysisResult>>(File.ReadAllText(_resultsFile)) ?? new();

            if (!_projects.Any()) SeedSampleData();
        }
        catch { SeedSampleData(); }
    }

    private void Persist()
    {
        File.WriteAllText(_projectsFile, JsonConvert.SerializeObject(_projects, Formatting.Indented));
    }

    private void PersistResults()
    {
        File.WriteAllText(_resultsFile, JsonConvert.SerializeObject(_results, Formatting.Indented,
            new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }));
    }

    private void SeedSampleData()
    {
        var p1 = new ProjectInput
        {
            Name = "Smart Factory Automation",
            Industry = IndustryType.Manufacturing,
            Status = ProjectStatus.PreInvestment,
            EstimatedCost = 850, AvailableBudget = 900, ExpectedRevenue = 1500,
            TimelineDays = 540, TeamSize = 12, SeniorExperts = 3,
            ActiveProjectsInOrg = 4, TotalOrgCapacity = 7,
            VendorCount = 3, VendorReliabilityScore = 6.5, HasSingleVendorDependency = false,
            MarketDemandScore = 7.2, RegulatoryRisk = 4.0, CompetitionIntensity = 6.0,
            TechComplexity = 7.5, GeopoliticalRisk = 3.5, SupplyChainRisk = 5.0,
            BreakEvenMonths = 30, Notes = "Greenfield factory automation with IoT integration."
        };

        var p2 = new ProjectInput
        {
            Name = "ERP System Modernization",
            Industry = IndustryType.Software,
            Status = ProjectStatus.InProgress,
            EstimatedCost = 200, AvailableBudget = 200, ExpectedRevenue = 500,
            TimelineDays = 270, TeamSize = 8, SeniorExperts = 4,
            ActiveProjectsInOrg = 3, TotalOrgCapacity = 6,
            VendorCount = 2, VendorReliabilityScore = 8.0, HasSingleVendorDependency = false,
            MarketDemandScore = 8.5, RegulatoryRisk = 2.0, CompetitionIntensity = 5.0,
            TechComplexity = 6.0, GeopoliticalRisk = 2.0, SupplyChainRisk = 2.0,
            BreakEvenMonths = 18,
            PercentComplete = 38, ActualCostToDate = 92, DaysElapsed = 104,
            Notes = "Cloud migration of legacy ERP to SAP S/4HANA."
        };

        var p3 = new ProjectInput
        {
            Name = "Highway Infrastructure Project",
            Industry = IndustryType.Infrastructure,
            Status = ProjectStatus.PreInvestment,
            EstimatedCost = 4200, AvailableBudget = 3800, ExpectedRevenue = 7000,
            TimelineDays = 1095, TeamSize = 45, SeniorExperts = 8,
            ActiveProjectsInOrg = 2, TotalOrgCapacity = 4,
            VendorCount = 1, VendorReliabilityScore = 5.0, HasSingleVendorDependency = true,
            MarketDemandScore = 6.0, RegulatoryRisk = 8.5, CompetitionIntensity = 3.0,
            TechComplexity = 8.0, GeopoliticalRisk = 7.0, SupplyChainRisk = 8.5,
            BreakEvenMonths = 84, Notes = "120km highway expansion with toll integration."
        };

        _projects.AddRange(new[] { p1, p2, p3 });
        Persist();

        // Pre-run analysis for samples
        foreach (var p in _projects)
            _results.Add(AIEngine.Analyze(p));
        PersistResults();
    }
}
