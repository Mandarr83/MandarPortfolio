using MandarPortfolio.API.Models;
using MandarPortfolio.API.Services;

namespace MandarPortfolio.API.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var educationService = serviceProvider.GetRequiredService<EducationService>();
        var skillsService = serviceProvider.GetRequiredService<SkillsService>();
        var projectsService = serviceProvider.GetRequiredService<ProjectsService>();

        // Seed Education
        if (await educationService.CountAsync() == 0)
        {
            var educations = new List<Education>
            {
                new()
                {
                    SrNo = 1,
                    Degree = "MCA (Master of Computer Applications)",
                    University = "Pune University",
                    InstituteName = "Cambridge Institute of Management & Computer Applications, Pune",
                    Score = "Pursuing",
                    Year = "2025 – Present",
                    DisplayOrder = 1
                },
                new()
                {
                    SrNo = 2,
                    Degree = "B.Com (Bachelor of Commerce)",
                    University = "Pune University",
                    InstituteName = "Pune University",
                    Score = "7.9 CGPA",
                    Year = "2022 – 2025",
                    DisplayOrder = 2
                },
                new()
                {
                    SrNo = 3,
                    Degree = "H.S.C (Higher Secondary Certificate)",
                    University = "State Board of Maharashtra",
                    InstituteName = "State Board of Maharashtra",
                    Score = "80%",
                    Year = "2021 – 2022",
                    DisplayOrder = 3
                },
                new()
                {
                    SrNo = 4,
                    Degree = "S.S.C (Secondary School Certificate)",
                    University = "State Board of Maharashtra",
                    InstituteName = "State Board of Maharashtra",
                    Score = "87%",
                    Year = "2019 – 2020",
                    DisplayOrder = 4
                }
            };
            await educationService.CreateManyAsync(educations);
        }

        // Seed Skills
        if (await skillsService.CountAsync() == 0)
        {
            var skills = new List<Skill>
            {
                new()
                {
                    Category = "Cloud & DevOps",
                    Icon = "bi-cloud",
                    DisplayOrder = 1,
                    Items = new List<SkillItem>
                    {
                        new() { Name = "Azure AI Search", Proficiency = 85 },
                        new() { Name = "Azure Functions", Proficiency = 90 },
                        new() { Name = "Azure Service Bus", Proficiency = 80 },
                        new() { Name = "Azure API Management", Proficiency = 80 },
                        new() { Name = "Azure Blob Storage", Proficiency = 85 },
                        new() { Name = "Azure OpenAI", Proficiency = 85 },
                        new() { Name = "Azure DevOps & CI/CD", Proficiency = 85 },
                        new() { Name = "Docker", Proficiency = 75 },
                        new() { Name = "Kubernetes", Proficiency = 70 },
                        new() { Name = "Terraform", Proficiency = 70 }
                    }
                },
                new()
                {
                    Category = "AI / ML",
                    Icon = "bi-robot",
                    DisplayOrder = 2,
                    Items = new List<SkillItem>
                    {
                        new() { Name = "RAG Architecture Design", Proficiency = 85 },
                        new() { Name = "Vector Search & Embeddings", Proficiency = 85 },
                        new() { Name = "OCR + AI Document Processing", Proficiency = 90 },
                        new() { Name = "Custom Skillsets", Proficiency = 80 },
                        new() { Name = "GPT Integration", Proficiency = 85 }
                    }
                },
                new()
                {
                    Category = "Backend Development",
                    Icon = "bi-code-slash",
                    DisplayOrder = 3,
                    Items = new List<SkillItem>
                    {
                        new() { Name = "C#", Proficiency = 90 },
                        new() { Name = ".NET Core / ASP.NET", Proficiency = 90 },
                        new() { Name = "Web API", Proficiency = 90 },
                        new() { Name = "Entity Framework", Proficiency = 85 },
                        new() { Name = "LINQ", Proficiency = 85 },
                        new() { Name = "SQL Server", Proficiency = 80 }
                    }
                },
                new()
                {
                    Category = "Frontend Development",
                    Icon = "bi-palette",
                    DisplayOrder = 4,
                    Items = new List<SkillItem>
                    {
                        new() { Name = "JavaScript", Proficiency = 80 },
                        new() { Name = "React.js", Proficiency = 75 },
                        new() { Name = "HTML5 & CSS3", Proficiency = 85 },
                        new() { Name = "Bootstrap", Proficiency = 85 }
                    }
                },
                new()
                {
                    Category = "Tools & Methodologies",
                    Icon = "bi-tools",
                    DisplayOrder = 5,
                    Items = new List<SkillItem>
                    {
                        new() { Name = "Git & GitHub", Proficiency = 85 },
                        new() { Name = "Visual Studio / VS Code", Proficiency = 90 },
                        new() { Name = "Postman / Swagger", Proficiency = 85 },
                        new() { Name = "Agile / Scrum", Proficiency = 80 },
                        new() { Name = "SOLID Principles", Proficiency = 80 }
                    }
                }
            };
            await skillsService.CreateManyAsync(skills);
        }

        // Seed Projects
        if (await projectsService.CountAsync() == 0)
        {
            var projects = new List<Project>
            {
                new()
                {
                    Title = "DWF Claims AI Automation Platform",
                    Description = "Architected an end-to-end AI-powered claims automation system for a UK insurance legal firm (DWF), comprising 5 integrated Azure Function pipelines handling the complete document lifecycle — from email ingestion and OCR extraction to FNOL submission and AI-driven semantic search.",
                    RealTimeUse = "In the insurance and legal industry, claims handlers receive hundreds of claim documents daily via email. Manually reading, extracting data, filing claims, and searching through past documents is extremely time-consuming and error-prone. This platform automates the entire workflow — emails are automatically ingested, documents are processed using AI-powered OCR, claim forms are auto-submitted to management systems, and all documents become instantly searchable through an AI Copilot. This dramatically reduces processing time from hours to minutes, eliminates human errors, and enables claims handlers to focus on decision-making rather than paperwork.",
                    Technologies = new List<string>
                    {
                        "C#", ".NET Core", "Azure Functions", "Azure AI Search",
                        "Azure OpenAI", "Azure Service Bus", "APIM",
                        "Microsoft Graph API", "Mistral AI", "Azure Blob Storage",
                        "GPT-4", "Vector Embeddings", "HMAC Authentication"
                    },
                    KeyFeatures = new List<string>
                    {
                        "Timer-triggered Email Ingestion pipeline using Microsoft Graph API to poll a claims mailbox every 5 minutes and extract PDF/image attachments to Azure Blob Storage",
                        "Blob-triggered OCR Extraction pipeline using Mistral AI / Azure AI Foundry for intelligent OCR on claim documents producing structured JSON output",
                        "API Integration pipeline mapping OCR output to FNOL claim forms with HMAC authentication and automated retry logic",
                        "Event-driven RAG Indexing pipeline via APIM and Azure Service Bus with a 5-stage Azure AI Search skillset (OCR, merge, GPT-4 reference extraction, text splitting, OpenAI vector embeddings)",
                        "Copilot RAG Query endpoint exposing hybrid BM25 + vector search filtered by claim reference for an AI Copilot interface"
                    },
                    Internship = "Azure Cloud & AI Engineer Intern",
                    InternshipPeriod = "Aug 2025 — March 2026",
                    Company = "Abstract Group Limited",
                    DisplayOrder = 1
                },
                new()
                {
                    Title = "Finance Management System",
                    Description = "Developed a comprehensive full-stack financial management solution for tracking personal and business expenses, income streams, and investments with real-time dashboards and secure role-based access.",
                    RealTimeUse = "Managing personal and business finances across multiple accounts, tracking expenses by category, monitoring investments, and generating financial reports is often done using spreadsheets which are error-prone and lack real-time insights. This system provides a centralized platform with automated categorization, visual dashboards showing spending patterns, income trends, and investment performance — helping users make informed financial decisions instantly rather than manually crunching numbers at month-end.",
                    Technologies = new List<string>
                    {
                        "ASP.NET Core", "C#", "Entity Framework",
                        "SQL Server", "React.js", "Azure DevOps"
                    },
                    KeyFeatures = new List<string>
                    {
                        "Secure user authentication and role-based access control for multi-user environments",
                        "Real-time financial dashboards with interactive charts for expense tracking, income monitoring, and investment analysis",
                        "Automated expense categorization and recurring transaction management",
                        "Comprehensive reporting module with exportable financial summaries",
                        "Responsive UI built with React.js for seamless desktop and mobile experience"
                    },
                    Internship = "Software Developer Intern",
                    InternshipPeriod = "Jan 2025 — Jul 2025",
                    Company = "CodingGrow IT Solution",
                    DisplayOrder = 2
                }
            };
            await projectsService.CreateManyAsync(projects);
        }
    }
}
