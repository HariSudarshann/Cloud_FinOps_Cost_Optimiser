using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;
using CloudFinOpsCostOptimiserApp.Services;
using CloudFinOpsCostOptimiserApp.Util;
using System.Globalization;

namespace CloudFinOpsCostOptimiserApp.Main
{
    public class MainModule
    {
        private static ICloudAccountService accountService;
        private static ITeamService teamService;
        private static IResourceService resourceService;
        private static ICostService costService;
        private static IBudgetService budgetService;
        private static IRecommendationService recommendationService;
        private static IReportService reportService;

        public static void Start()
        {
            try
            {
                accountService = new CloudAccountService();
                teamService = new TeamService();
                resourceService = new ResourceService();
                budgetService = new BudgetService();
                costService = new CostService(budgetService);   // same instance, so the event reaches us
                recommendationService = new RecommendationService();
                reportService = new ReportService();

                budgetService.BudgetThresholdCrossed += OnBudgetThresholdCrossed;

                bool running = true;
                while (running)
                {
                    ShowMenu();
                    string choice = Console.ReadLine();
                    if (choice == null) break;
                    Console.WriteLine();

                    try
                    {
                        switch (choice.Trim())
                        {
                            case "1": RegisterCloudAccount(); break;
                            case "2": RegisterTeam(); break;
                            case "3": RegisterResource(); break;
                            case "4": CreateTag(); break;
                            case "5": TagResource(); break;
                            case "6": AddCostRecord(); break;
                            case "7": DefineBudget(); break;
                            case "8": ShowBudgetStatus(); break;
                            case "9": RaiseRecommendation(); break;
                            case "10": AcceptRecommendation(); break;
                            case "11": RejectRecommendation(); break;
                            case "12": ApplyRecommendation(); break;
                            case "13": ListRecommendations(); break;
                            case "14": ReportMonthToDatePerTeam(); break;
                            case "15": ReportTopResources(); break;
                            case "16": ReportSavings(); break;
                            case "17": ViewMasterData(); break;
                            case "18": ViewAlerts(); break;
                            case "0": running = false; break;
                            default: ShowError("Invalid option. Please choose a number from the menu."); break;
                        }
                    }
                    catch (FinOpsException ex)
                    {
                        ShowError(ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        ShowError(ex.Message);
                    }
                    catch (Exception ex)
                    {
                        ShowError("Unexpected error: " + ex.Message);
                    }

                    if (running)
                    {
                        Console.WriteLine();
                        Console.Write("Press Enter to continue...");
                        Console.ReadLine();
                    }
                }

                budgetService.BudgetThresholdCrossed -= OnBudgetThresholdCrossed;
                Console.WriteLine("Goodbye.");
            }
            catch (Exception ex)
            {
                ShowError("The application could not start: " + ex.Message);
            }
            finally
            {
                DBConnection.CloseConnection();
            }
        }

        // ---------- Menu ----------

        private static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=========== Cloud FinOps Cost Optimiser ===========");
            Console.WriteLine(" Setup");
            Console.WriteLine("   1. Register cloud account          (FR1)");
            Console.WriteLine("   2. Register team                   (FR1)");
            Console.WriteLine("   3. Register resource               (FR1)");
            Console.WriteLine("   4. Create tag                      (FR1)");
            Console.WriteLine("   5. Tag a resource                  (FR1, many-to-many)");
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine(" Costs and budgets");
            Console.WriteLine("   6. Add daily cost record           (FR2, FR3, FR4)");
            Console.WriteLine("   7. Define team budget              (FR4)");
            Console.WriteLine("   8. Show budget status and forecast (FR4)");
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine(" Recommendations");
            Console.WriteLine("   9. Raise recommendation            (FR5)");
            Console.WriteLine("  10. Accept recommendation           (FR5)");
            Console.WriteLine("  11. Reject recommendation           (FR5)");
            Console.WriteLine("  12. Apply recommendation            (FR5, BR4)");
            Console.WriteLine("  13. List recommendations");
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine(" Reports");
            Console.WriteLine("  14. R1 Month-to-date cost per team");
            Console.WriteLine("  15. R2 Ten most expensive resources");
            Console.WriteLine("  16. R3 Savings identified vs realised");
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine(" Views");
            Console.WriteLine("  17. View accounts, teams, resources, tags and budgets");
            Console.WriteLine("  18. View budget alerts");
            Console.WriteLine("   0. Exit");
            Console.WriteLine("===================================================");
            Console.Write("Choose an option: ");
        }

        // ---------- Menu actions ----------

        private static void RegisterCloudAccount()
        {
            string name = ReadText("Account name: ");
            string provider = ReadText("Provider (AWS / Azure / GCP): ");

            int id = accountService.RegisterCloudAccount(new CloudAccount(0, name, provider, DateTime.Now));
            ShowSuccess($"Cloud account saved with ID {id}.");
        }

        private static void RegisterTeam()
        {
            string name = ReadText("Team name: ");
            string owner = ReadText("Team owner name: ");

            int id = teamService.RegisterTeam(new Team(0, name, owner));
            ShowSuccess($"Team saved with ID {id}.");
        }

        private static void RegisterResource()
        {
            int accountId = ReadInt("Cloud account ID: ");
            string providerId = ReadText("Provider resource ID (e.g. i-0abc123): ");
            string name = ReadText("Resource name: ");
            string type = ReadText("Resource type (e.g. EC2 instance): ");

            int id = resourceService.RegisterResource(new Resource(0, accountId, providerId, name, type));
            ShowSuccess($"Resource saved with ID {id}.");
        }

        private static void CreateTag()
        {
            string key = ReadText("Tag key (e.g. team or env): ");
            string value = ReadText("Tag value: ");
            int teamId = ReadInt("Team ID (enter 0 if this is not a team tag): ", minimum: 0);

            int id = resourceService.CreateTag(new Tag(0, key, value, teamId == 0 ? (int?)null : teamId));
            ShowSuccess($"Tag saved with ID {id}.");
        }

        private static void TagResource()
        {
            int resourceId = ReadInt("Resource ID: ");
            int tagId = ReadInt("Tag ID: ");

            resourceService.TagResource(resourceId, tagId);
            ShowSuccess("Tag attached to resource.");
        }

        private static void AddCostRecord()
        {
            int resourceId = ReadInt("Resource ID: ");
            DateTime date = ReadDate("Record date (yyyy-MM-dd): ");
            decimal cost = ReadDecimal("Cost for the day: ", minimum: 0);
            decimal util = ReadDecimal("Average utilisation % (0-100): ", minimum: 0, maximum: 100);

            // If a threshold is crossed, OnBudgetThresholdCrossed runs during this call.
            BudgetStatus status = costService.AddCostRecord(resourceId, date, cost, util);

            if (status.TeamName == "Unallocated")
            {
                ShowWarning("Cost saved under Unallocated because the resource has no team tag.");
                return;
            }

            if (status.BudgetAmount == 0)
            {
                ShowWarning($"Cost saved. No budget is defined for {status.TeamName} this month.");
                return;
            }

            ShowSuccess("Cost record saved.");
            PrintBudgetStatus(status);
        }

        // Event handler: runs each time BudgetService announces a new alert.
        private static void OnBudgetThresholdCrossed(object sender, BudgetAlertEventArgs e)
        {
            ShowWarning($"ALERT: {e.TeamName} has reached {e.ConsumedPct}% of its budget " +
                        $"({e.MonthToDate:N2} of {e.BudgetAmount:N2}) at {e.RaisedAt:yyyy-MM-dd HH:mm}.");
        }

        private static void DefineBudget()
        {
            int teamId = ReadInt("Team ID: ");
            DateTime month = ReadDate("Budget month (any date in the month, yyyy-MM-dd): ");
            decimal amount = ReadDecimal("Budget amount: ", minimum: 0.01m);

            int id = budgetService.DefineBudget(teamId, month, amount);
            ShowSuccess($"Budget saved with ID {id}.");
        }

        private static void ShowBudgetStatus()
        {
            int teamId = ReadInt("Team ID: ");
            DateTime asOf = ReadDate("As-of date (yyyy-MM-dd): ");

            PrintBudgetStatus(budgetService.GetBudgetStatus(teamId, asOf));
        }

        private static void RaiseRecommendation()
        {
            int resourceId = ReadInt("Resource ID: ");
            string reason = ReadText("Reason (e.g. low utilisation): ");
            decimal saving = ReadDecimal("Estimated monthly saving: ", minimum: 0);

            int id = recommendationService.RaiseRecommendation(resourceId, reason, saving);
            ShowSuccess($"Recommendation saved with ID {id}, status Open.");
        }

        private static void AcceptRecommendation()
        {
            int id = ReadInt("Recommendation ID: ");
            recommendationService.AcceptRecommendation(id);
            ShowSuccess("Recommendation accepted.");
        }

        private static void RejectRecommendation()
        {
            int id = ReadInt("Recommendation ID: ");
            recommendationService.RejectRecommendation(id);
            ShowSuccess("Recommendation rejected.");
        }

        private static void ApplyRecommendation()
        {
            int id = ReadInt("Recommendation ID: ");
            decimal realised = ReadDecimal("Realised saving so far: ", minimum: 0);

            recommendationService.ApplyRecommendation(id, realised);
            ShowSuccess("Recommendation applied.");
        }

        private static void ListRecommendations()
        {
            var list = recommendationService.GetAllRecommendations();
            if (list.Count == 0) { ShowWarning("No recommendations yet."); return; }

            Console.WriteLine($"{"ID",-5} {"Resource",-9} {"Status",-10} {"Estimated",12} {"Realised",12}  Reason");
            foreach (var r in list)
                Console.WriteLine($"{r.RecommendationId,-5} {r.ResourceId,-9} {r.Status,-10} {r.EstimatedSaving,12:N2} {r.RealisedSaving,12:N2}  {r.Reason}");
        }

        private static void ReportMonthToDatePerTeam()
        {
            DateTime date = ReadDate("Report date (yyyy-MM-dd): ");
            var rows = reportService.GetMonthToDateCostPerTeam(date);
            if (rows.Count == 0) { ShowWarning("No cost records found for this month."); return; }

            Console.WriteLine($"{"Team",-20} {"Month-to-date",15}");
            foreach (var row in rows)
                Console.WriteLine($"{row.TeamName,-20} {row.MonthToDateCost,15:N2}");
        }

        private static void ReportTopResources()
        {
            var rows = reportService.GetTopExpensiveResources(10);
            if (rows.Count == 0) { ShowWarning("No cost records found."); return; }

            Console.WriteLine($"{"Resource",-22} {"Account",-18} {"Team",-14} {"Total cost",12} {"Avg util %",11}");
            foreach (var row in rows)
                Console.WriteLine($"{row.ResourceName,-22} {row.AccountName,-18} {row.TeamName,-14} {row.TotalCost,12:N2} {row.AvgUtilisationPct,11:N2}");
        }

        private static void ReportSavings()
        {
            SavingsSummary s = reportService.GetSavingsSummary();
            Console.WriteLine($"Savings identified (Open, Accepted, Applied): {s.SavingsIdentified:N2}");
            Console.WriteLine($"Savings realised (Applied):                   {s.SavingsRealised:N2}");
        }

        private static void ViewMasterData()
        {
            Console.WriteLine("-- Cloud accounts --");
            foreach (var a in accountService.GetAllCloudAccounts())
                Console.WriteLine($"  [{a.AccountId}] {a.AccountName} ({a.Provider})");

            Console.WriteLine("-- Teams --");
            foreach (var t in teamService.GetAllTeams())
                Console.WriteLine($"  [{t.TeamId}] {t.TeamName}, owner {t.OwnerName}");

            Console.WriteLine("-- Resources --");
            foreach (var r in resourceService.GetAllResources())
                Console.WriteLine($"  [{r.ResourceId}] {r.ResourceName} ({r.ResourceType}), account {r.AccountId}");

            Console.WriteLine("-- Tags --");
            foreach (var t in resourceService.GetAllTags())
                Console.WriteLine($"  [{t.TagId}] {t.TagKey}={t.TagValue}" + (t.TeamId.HasValue ? $", team {t.TeamId}" : string.Empty));

            Console.WriteLine("-- Budgets --");
            foreach (var b in budgetService.GetAllBudgets())
                Console.WriteLine($"  [{b.BudgetId}] team {b.TeamId}, {b.BudgetMonth:MMMM yyyy}, amount {b.Amount:N2}");
        }

        private static void ViewAlerts()
        {
            var alerts = budgetService.GetAllAlerts();
            if (alerts.Count == 0) { ShowWarning("No budget alerts have been raised."); return; }

            foreach (var a in alerts)
                Console.WriteLine($"[{a.AlertId}] budget {a.BudgetId}: threshold {a.ThresholdPct}%, consumed {a.ConsumedPct}% at {a.RaisedAt:yyyy-MM-dd HH:mm}");
        }

        // ---------- Output helpers ----------

        private static void PrintBudgetStatus(BudgetStatus s)
        {
            Console.WriteLine($"Team:               {s.TeamName}");
            Console.WriteLine($"Budget:             {s.BudgetAmount:N2}");
            Console.WriteLine($"Month-to-date:      {s.MonthToDateCost:N2}");
            Console.WriteLine($"Consumed:           {s.ConsumedPct}%");
            Console.WriteLine($"Month-end forecast: {s.ForecastMonthEnd:N2}");

            if (s.ConsumedPct >= 100)
                ShowError($"OVER BUDGET: {s.TeamName} has spent {s.MonthToDateCost - s.BudgetAmount:N2} more than its budget.");

            if (s.AlertRaised)
                ShowWarning("80% threshold alert: raised for this month.");
            else
                Console.WriteLine("80% threshold alert: not reached yet.");
        }

        private static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        private static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        private static void ShowWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        // ---------- Input helpers (validate before use, never crash) ----------

        private static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Length > 0) return input;
                ShowError("This field cannot be empty.");
            }
        }

        private static int ReadInt(string prompt, int minimum = 1)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                    && value >= minimum)
                    return value;
                ShowError($"Please enter a whole number of at least {minimum}.");
            }
        }

        private static decimal ReadDecimal(string prompt, decimal minimum = 0, decimal maximum = decimal.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                    && value >= minimum && value <= maximum)
                    return value;
                ShowError($"Please enter a number between {minimum} and {maximum}.");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact((Console.ReadLine() ?? string.Empty).Trim(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime value))
                    return value;
                ShowError("Please enter a date in the format yyyy-MM-dd.");
            }
        }
    }
}
