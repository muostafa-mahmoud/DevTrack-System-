using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using System.Threading;

namespace DevTrackSystem.Services
{
    public class MarketAlignmentService : IHostedService, IDisposable
    {
        private readonly IServiceProvider _serviceProvider;
        private Timer _timer;

        public MarketAlignmentService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            // Run every 24 hours (simulated as 10 minutes for demo)
            // Delayed start by 10 seconds to ensure main app initialization completes
            _timer = new Timer(DoWork, null, TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(10));
            return Task.CompletedTask;
        }

        private void DoWork(object state)
        {
            try 
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    
                    // Check if database is accessible before proceeding
                    if (!context.Database.CanConnect()) return;
                
                // 1. Simulate Fetching Data from LinkedIn/Indeed
                var signals = new List<MarketSkillSignal>
                {
                    new MarketSkillSignal { SkillName = "Next.js", Source = "LinkedIn", FrequencyScore = 85, TrendDirection = TrendDirection.Rising, TrackSlug = "frontend" },
                    new MarketSkillSignal { SkillName = "Rust", Source = "Indeed", FrequencyScore = 40, TrendDirection = TrendDirection.Rising, TrackSlug = "backend" },
                    new MarketSkillSignal { SkillName = "Kubernetes", Source = "LinkedIn", FrequencyScore = 92, TrendDirection = TrendDirection.Stable, TrackSlug = "devops" },
                    new MarketSkillSignal { SkillName = "PostgreSQL", Source = "Indeed", FrequencyScore = 78, TrendDirection = TrendDirection.Stable, TrackSlug = "backend" }
                };

                var skillNames = signals.Select(s => s.SkillName).ToList();
                var sources = signals.Select(s => s.Source).ToList();

                var existingSignals = context.MarketSkillSignals
                    .Where(s => skillNames.Contains(s.SkillName) && sources.Contains(s.Source))
                    .ToList();

                foreach (var signal in signals)
                {
                    var existing = existingSignals
                        .FirstOrDefault(s => s.SkillName == signal.SkillName && s.Source == signal.Source);

                    if (existing != null)
                    {
                        existing.FrequencyScore = signal.FrequencyScore;
                        existing.TrendDirection = signal.TrendDirection;
                        existing.CapturedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        context.MarketSkillSignals.Add(signal);
                    }
                }

                context.SaveChanges();
                }
            }
            catch (Exception)
            {
                // Silently fail in background to avoid crashing the app
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
