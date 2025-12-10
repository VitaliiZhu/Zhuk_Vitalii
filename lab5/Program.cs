using System;
using System.Collections.Generic;
using System.Linq;

public class MitigationAction
{
    public string Code { get; set; } 
    public string Description { get; set; } 
}

public class RiskEvent
{
    public string Code { get; set; }
    public string Description { get; set; }
    public double Probability { get; set; } 
    public double Loss { get; set; }        
    public double VRER { get; private set; } 

    public MitigationAction Action { get; set; }
    public double PostMitigationProbability { get; set; } 
    public double PostMitigationLoss { get; set; }       
    public double EVRER { get; private set; } 
    public double Reduction { get; private set; }

    public string Priority { get; set; } 

    public RiskEvent(string code, string desc, double prob, double loss)
    {
        Code = code;
        Description = desc;
        Probability = prob;
        Loss = loss;
        VRER = Probability * Loss;
        PostMitigationProbability = Probability;
        PostMitigationLoss = Loss;
        EVRER = VRER;
        Reduction = 0;
    }

    public void EvaluateAfterMitigation()
    {
        if (Action != null || (PostMitigationProbability != Probability || PostMitigationLoss != Loss))
        {
            
            EVRER = PostMitigationProbability * PostMitigationLoss;
            
            Reduction = VRER - EVRER;
        }
        else
        {
            
            EVRER = VRER;
            Reduction = 0;
        }
    }
}

public class RiskManager
{
    private List<RiskEvent> riskEvents;
    private List<MitigationAction> actions;

    public RiskManager()
    {
        
        actions = new List<MitigationAction>
        {
            new MitigationAction { Code = "ev1", Description = "Попереднє навчання членів проектного колективу" }, 
            new MitigationAction { Code = "ev2", Description = "Узгодження детального переліку вимог до ПЗ із замовником" }, 
            new MitigationAction { Code = "ev4", Description = "Точне слідування вимогам замовника з узгодженого переліку вимог" },
            new MitigationAction { Code = "ev6", Description = "Експертна оцінка програмного проекту досвідченим стороннім консультантом" }, 
            new MitigationAction { Code = "ev12", Description = "Реорганізація роботи проектного колективу (перекриття обов'язків)" }, 
            new MitigationAction { Code = "ev15", Description = "Придбання більш продуктивної бази даних" }, 
            new MitigationAction { Code = "ev17", Description = "Реорганізація роботи колективу залежно від рівня труднощів завдань" }, 
            new MitigationAction { Code = "ev19", Description = "Аналіз доцільності розроблення даного ПЗ" } 
        };
    
        riskEvents = new List<RiskEvent>
        {
            new RiskEvent("t1_R", "Затримки у постачанні обладнання", 0.5, 0.6),
            new RiskEvent("t6_R", "Недостатня продуктивність бази даних", 0.8, 0.7), 
            
            new RiskEvent("c1_R", "Недооцінювання витрат на реалізацію проекту", 0.9, 0.9), 
            
            new RiskEvent("p3_R", "Потреба зміни користувацьких вимог", 0.7, 0.8), 
            new RiskEvent("p6_R", "Недооцінювання тривалості етапів реалізації проекту", 0.6, 0.7), 

            new RiskEvent("m4_R", "Недостатня компетентність менеджера", 0.4, 0.7), 
            new RiskEvent("m13_R", "Надмірне документування результатів", 0.5, 0.5) 
        };
    }

    public void PrioritizeRisks()
    {
        Console.WriteLine("\n=== ЕТАП 2: АНАЛІЗ РИЗИКІВ (Пріоритизація за VRER) ===");

        double min = riskEvents.Min(e => e.VRER);
        double max = riskEvents.Max(e => e.VRER);
        double range = max - min;

        double mpr = range / 3.0;

        double boundaryLow = min + mpr;
        double boundaryMedium = min + 2 * mpr;

        Console.WriteLine($"[I] Мінімальна величина ризику (min): {min:F2}");
        Console.WriteLine($"[I] Максимальна величина ризику (max): {max:F2}");
        Console.WriteLine($"[I] Крок пріоритету (mpr): {mpr:F2}");
        Console.WriteLine($"[I] Інтервали: Низький (< {boundaryLow:F2}), Середній (від {boundaryLow:F2} до < {boundaryMedium:F2}), Високий (>= {boundaryMedium:F2})");

        Console.WriteLine("\n| Код | Ризикова подія | Ймовірність | Збиток | VRER (Величина Ризику) | Пріоритет (HER/MER/LER) |");
        Console.WriteLine("|:---:|:---:|:---:|:---:|:---:|:---:|");

        foreach (var e in riskEvents.OrderByDescending(r => r.VRER))
        {
            if (e.VRER >= boundaryMedium)
                e.Priority = "Високий (HER)";
            else if (e.VRER >= boundaryLow)
                e.Priority = "Середній (MER)";
            else
                e.Priority = "Низький (LER)";

            Console.WriteLine($"| {e.Code} | {e.Description} | {e.Probability:F2} | {e.Loss:F2} | {e.VRER:F2} | {e.Priority} |");
        }
    }

    public void PlanMitigation()
    {
        Console.WriteLine("\n=== ЕТАП 3: ПЛАНУВАННЯ РИЗИКІВ (Призначення заходів) ===");

        riskEvents.First(e => e.Code == "t1_R").Action = actions.First(a => a.Code == "ev6");
        riskEvents.First(e => e.Code == "t6_R").Action = actions.First(a => a.Code == "ev15"); 
        riskEvents.First(e => e.Code == "c1_R").Action = actions.First(a => a.Code == "ev19"); 
        riskEvents.First(e => e.Code == "p3_R").Action = actions.First(a => a.Code == "ev2"); 
        riskEvents.First(e => e.Code == "p6_R").Action = actions.First(a => a.Code == "ev1"); 
        riskEvents.First(e => e.Code == "m4_R").Action = actions.First(a => a.Code == "ev12"); 
        riskEvents.First(e => e.Code == "m13_R").Action = actions.First(a => a.Code == "ev4");

        foreach (var e in riskEvents.OrderByDescending(r => r.VRER))
        {
            Console.WriteLine($"[+] Ризик {e.Code} ({e.Priority}): Захід: {e.Action.Code} - {e.Action.Description}");
        }
    }

    public void MonitorAndEvaluate()
    {
        Console.WriteLine("\n=== ЕТАП 4: МОНІТОРИНГ РИЗИКІВ (Оцінка ефективності заходів) ===");

       
        riskEvents.First(e => e.Code == "c1_R").PostMitigationProbability = 0.3; 
        riskEvents.First(e => e.Code == "c1_R").PostMitigationLoss = 0.4;        

        riskEvents.First(e => e.Code == "t6_R").PostMitigationProbability = 0.4; 
        riskEvents.First(e => e.Code == "t6_R").PostMitigationLoss = 0.5;        

        riskEvents.First(e => e.Code == "p3_R").PostMitigationProbability = 0.3; 
        riskEvents.First(e => e.Code == "p3_R").PostMitigationLoss = 0.5;        

        riskEvents.First(e => e.Code == "m13_R").PostMitigationProbability = 0.4; 
        riskEvents.First(e => e.Code == "m13_R").PostMitigationLoss = 0.2;        

        Console.WriteLine("| Код | VRER (До) | Пріоритет | Захід | PostProb | PostLoss | EVRER (Після) | Зменшення | Ефективність |");
        Console.WriteLine("|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|");

        foreach (var e in riskEvents.OrderByDescending(r => r.Reduction))
        {
            e.EvaluateAfterMitigation(); 

            string actionCode = e.Action?.Code ?? "N/A";
            string effectiveness;

            if (e.Reduction > 0.001) 
            {
                effectiveness = "Ефективний";
            }
            else if (e.Reduction < -0.001)
            {
                effectiveness = "Негативний"; 
            }
            else if (e.Action != null)
            {
                effectiveness = "Нейтральний (0)";
            }
            else
            {
                effectiveness = "N/A";
            }

            Console.WriteLine($"| {e.Code} | {e.VRER:F2} | {e.Priority} | {actionCode} | {e.PostMitigationProbability:F2} | {e.PostMitigationLoss:F2} | {e.EVRER:F2} | {e.Reduction:F2} | {effectiveness} |");
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=========================================================");
        Console.WriteLine("  ПЗ \"УПРАВЛІННЯ РИЗИКАМИ\" (МЕТОД З ЛАБОРАТОРНОЇ №5)");
        Console.WriteLine("=========================================================");

        try
        {
            var manager = new RiskManager();

            manager.PrioritizeRisks();

            manager.PlanMitigation();

            manager.MonitorAndEvaluate();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ПОМИЛКА ВИКОНАННЯ]: Сталася непередбачена помилка: {ex.Message}");
            Console.WriteLine("Перевірте, чи всі коди ризиків та заходів збігаються з тими, що були ініціалізовані.");
        }
    }
}