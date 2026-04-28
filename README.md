🚀 DevTrack: Intelligent Career Architect
DevTrack is a full-stack mentoring ecosystem built to automate the transition from student to Junior Developer. It replaces generic learning with a Data-Driven Recommendation Engine and Gated Progression Logic.

🏗 System Architecture
The system follows a Clean Architecture pattern using C# / .NET with an MVC (Model-View-Controller) implementation to ensure separation of concerns and scalability.

Core Modules
Assessment Engine: A logic-based survey module that processes user inputs to calculate "Track Affinity Scores."

Roadmap Generator: A dynamic content delivery system that fetches sequential learning modules based on the selected career path.

Submission & Validation: A progress-tracking module where students submit project artifacts (links/files) for milestone verification.

Admin Oversight: A management dashboard for mentors to update curriculum tracks and monitor student engagement metrics.

📊 Database Schema (SQL)
The system utilizes Entity Framework Core for ORM, managing a relational database structured to handle complex mentoring workflows:

Students: Profiles, authentication, and current track status.

Tracks: Metadata for various specializations (e.g., Backend, Frontend, UI/UX).

Roadmaps: Parent container for sequential learning phases.

TaskItems: Individual granular requirements and resources.

Certificates: Relational records linking completed tracks to user achievements.

🛠 Technical Implementation Details
Authentication: Secure user login and role-based access control (RBAC).

Data Persistence: SQL Server backend with optimized queries for tracking real-time student progress.

Validation Logic: Gated workflows where Phase(N+1) remains locked until Phase(N) requirements meet the system's definition of "Done."

📈 Roadmap for Future Development
AI Integration: Transitioning the survey engine to an LLM-based advisor for more nuanced career guidance.

Live Mentorship: Peer-to-peer code review integration.

GitHub API Integration: Automated task verification by checking repository commits directly.
