#!/usr/bin/env dotnet
#:include ../../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterTPPlan.cs
#:property PublishAot=false

// Plays the Beastmaster's TP plan (concept 01, "Die Rotation als Ganzes: Wohin die TP gehen") through fights and holds it
// against the rule it replaced. The plugin's own file is compiled in, so what is judged here is what runs in the game.
// `dotnet run TPPlan.cs [fights]` prints the damage from TP against that rule, by level and one to three enemies;
// it fails when a cell falls below the floor, a step cannot go, a full gauge waits or the law of the combos differs.
// `--self-test` also shows that rules known to be worse fail the same checks.

using RotationSolver.Rotations.Limited.Beastmaster;
using Step = RotationSolver.Rotations.Limited.Beastmaster.BeastmasterTPPlan.Step;
using State = RotationSolver.Rotations.Limited.Beastmaster.BeastmasterTPPlan.State;
using Rules = RotationSolver.Rotations.Limited.Beastmaster.BeastmasterTPPlan.Rules;

// One weave slot: half a GCD.
const float Slot = 1.25f;
// Below this the plan is not worth its code: the weakest cell, level 30 on three enemies, stands at 1.05.
const double Floor = 1.03;

var selfTest = Array.IndexOf(args, "--self-test") >= 0;
var fights = args.Length > 0 && int.TryParse(args[0], out var n) ? n : 40;
var failures = Law();
failures += Judge("plan", static (in State s, in Rules r) => BeastmasterTPPlan.Choose(s, r), fights, true);
Chains("plan", static (in State s, in Rules r) => BeastmasterTPPlan.Choose(s, r), fights);
if (selfTest)
{
    Expect("the rule before", static (in State s, in Rules r) => Old(s, r, false));
    Expect("nothing ever goes", static (in State s, in Rules r) => Step.Wait);
    Expect("each skill as soon as it is ready", static (in State s, in Rules r) => BeastmasterTPPlan.Ready(s, Step.Finisher, r) ? Step.Finisher
        : BeastmasterTPPlan.Ready(s, Step.Axe, r) ? Step.Axe : BeastmasterTPPlan.Ready(s, Step.Trick, r) ? Step.Trick : Step.Wait);
    Expect("the plan without refills", static (in State s, in Rules r) => BeastmasterTPPlan.Choose(s, r with { HasRally = false, HasCheer = false }));
    Expect("the plan without a familiar", static (in State s, in Rules r) => BeastmasterTPPlan.Choose(s, r with { HasTrick = false }));
}

Console.WriteLine(failures == 0 ? "tp plan: ok" : $"tp plan: {failures} failure(s)");
return failures == 0 ? 0 : 1;

void Expect(string name, Rule rule)
{
    if (Judge(name, rule, 10, false) == 0)
    {
        Console.WriteLine($"SELF-TEST: \"{name}\" passes every check");
        failures++;
    }
}

// The measured factors: 1.2 instinctive, 1.5 intentional, 2.0 Universality, the second combo of a chain 1.5 times that.
static int Law()
{
    var rules = World(50, new Random(1), out _, out _) with { TrickAffinity = 0, TrickLeast = 500, TrickMost = 1250 };
    var state = new State { Own = 100, Familiar = 100, Heart = BeastmasterTPPlan.NoHeart };
    var wrong = 0;
    void Is(string what, float dealt, float expected)
    {
        if (MathF.Abs(dealt - expected) > 0.01f)
        {
            Console.WriteLine($"LAW: {what} deals {dealt}, measured {expected}");
            wrong++;
        }
    }

    Is("the Trick that opens", BeastmasterTPPlan.Play(ref state, Step.Trick, rules), 500);
    Is("an axe clockwise after it", BeastmasterTPPlan.Play(ref state, Step.Axe, rules), 400 * 2.5f);
    state.Own = 250;
    state.AxeIn = 0;
    Is("a finisher as Universality on the second place", BeastmasterTPPlan.Play(ref state, Step.Finisher, rules), 1200 * 4f);
    state.Familiar = 100;
    state.TrickIn = 0;
    Is("a Trick after the Universality, which ends the chain", BeastmasterTPPlan.Play(ref state, Step.Trick, rules), 500);
    state = new State { Own = 100, Familiar = 250, Heart = 1, HeartLeft = 6 };
    Is("a Trick not clockwise", BeastmasterTPPlan.Play(ref state, Step.Trick, rules), 1250 * 2.2f);
    return wrong;
}

static int Judge(string name, Rule rule, int fights, bool print)
{
    var bad = 0;
    var refused = false;
    foreach (var level in new[] { 16, 30, 45, 50 })
    {
        var line = $"level {level}:";
        for (var enemies = 1; enemies <= 3; enemies++)
        {
            double before = 0, now = 0;
            foreach (var seconds in new[] { 35, 50, 70, 90, 120, 150, 200, 300 })
            {
                for (var k = 0; k < fights; k++)
                {
                    var r = new Random((level * 100000) + (seconds * 100) + k);
                    var world = World(level, r, out var own, out var pet);
                    // The plugin reads the Trick's stated potency, not that a familiar deals 1.35 times as much per potency.
                    var known = world with { TrickLeast = world.TrickLeast / 1.35f, TrickMost = world.TrickMost / 1.35f };
                    var steps = (int)(seconds / Slot) + r.Next(8);
                    var seed = r.Next();
                    var around = enemies;
                    before += Fight(world, own, pet, steps, seed, enemies, (st, left) =>
                        Old(st, world, world.HasFinisher && around >= 2 && left * own > 250 - st.Own)) / seconds;
                    now += Fight(world, own, pet, steps, seed, enemies, (st, _) =>
                    {
                        var step = rule(st, known);
                        refused |= !BeastmasterTPPlan.Ready(st, step, known)
                            || (step == Step.Wait && st.Own >= known.Full && st.AxeIn <= 0);
                        return step;
                    }) / seconds;
                }
            }

            line += $" {now / before:F3}";
            bad += now / before < Floor ? 1 : 0;
        }

        if (print)
        {
            Console.WriteLine($"{name}, {line}");
        }
    }

    if (refused && print)
    {
        Console.WriteLine($"{name}: a step that cannot go, or a full gauge that waits");
    }

    return bad + (refused ? 1 : 0);
}

// Short fights one after another, most of the fights outside the boards: the TP stay from one to the next (measured: at
// least part of them), so what a fight leaves unspent the next one spends; `kept` is the share that stays.
static void Chains(string name, Rule rule, int runs)
{
    const int pack = 3;
    const float pause = 7f; // the median pause between two fights outside the boards
    foreach (var kept in new[] { 1f, 0f })
    {
        foreach (var level in new[] { 16, 30, 45, 50 })
        {
            var line = $"{name}, level {level}, short fights in a row, {kept:P0} of the TP stay, {pack} enemies:";
            foreach (var seconds in new[] { 6, 11, 20, 35 })
            {
                double before = 0, now = 0;
                for (var k = 0; k < runs; k++)
                {
                    var r = new Random((level * 100000) + (seconds * 100) + k);
                    var world = World(level, r, out var own, out var pet);
                    var known = world with { TrickLeast = world.TrickLeast / 1.35f, TrickMost = world.TrickMost / 1.35f };
                    var seed = r.Next();
                    State a = new() { Heart = BeastmasterTPPlan.NoHeart }, b = a;
                    for (var fight = 0; fight < 12; fight++)
                    {
                        var steps = (int)(seconds / Slot);
                        before += FightFrom(ref a, world, own, pet, steps, seed + fight, pack, (st, left) =>
                            Old(st, world, world.HasFinisher && left * own > world.Full - st.Own));
                        now += FightFrom(ref b, world, own, pet, steps, seed + fight, pack, (st, _) => rule(st, known));
                        Between(ref a, world, kept);
                        Between(ref b, world, kept);
                    }
                }

                line += before > 0 ? $" {seconds} s {now / before:F3}" : $" {seconds} s no TP spent";
            }

            Console.WriteLine(line);
        }
    }

    static void Between(ref State s, in Rules w, float kept)
    {
        // Hearts and chains end in the pause, the recasts run on.
        for (var i = 0; i < (int)(pause / Slot); i++)
        {
            BeastmasterTPPlan.Play(ref s, Step.Wait, w);
        }

        s.Own *= kept;
        s.Familiar *= kept;
    }
}

static Rules World(int level, Random r, out float own, out float pet)
{
    float U(double a, double b) => (float)(a + (b - a) * r.NextDouble());
    own = U(3.4, 4.7); pet = U(3.4, 5);
    var rho = U(1, 1.7); var wide = r.Next(5) == 0;
    return new Rules
    {
        AxeNeed = 100, TrickNeed = 100, Full = 250, AxeLeast = 400, AxeMost = 1000,
        TrickLeast = (wide ? 450 : 500) * rho, TrickMost = (wide ? 1500 : 1250) * rho, FinisherPotency = 1200,
        RallyBase = 40, RallyEach = 70, CheerBase = 30, CheerEach = 70, MostStacks = 3, RefillRecast = level >= 48 ? 72 : 96,
        AxeRecast = 4, TrickRecast = 3, HeartLasts = 6, HasTrick = true, HasRally = level >= 28, HasCheer = level >= 40,
        HasFinisher = level >= 50, TrickAffinity = r.Next(4),
    };
}

static float Fight(in Rules w, float own, float pet, int steps, int seed, int enemies, Func<State, int, Step> rule)
{
    var st = new State { Heart = BeastmasterTPPlan.NoHeart };
    return FightFrom(ref st, w, own, pet, steps, seed, enemies, rule);
}

static float FightFrom(ref State st, in Rules w, float own, float pet, int steps, int seed, int enemies, Func<State, int, Step> rule)
{
    var reach = enemies == 1 ? 1f : enemies == 2 ? 1.4f : 1.85f;
    var r = new Random(seed); var sum = 0f;
    for (var i = 0; i < steps; i++)
    {
        var step = r.NextDouble() < 0.2 ? Step.Wait : rule(st, steps - i);
        if (!BeastmasterTPPlan.Ready(st, step, w)) step = Step.Wait;
        var tp = st.Familiar;
        sum += BeastmasterTPPlan.Play(ref st, step, w);
        st.Own = Math.Min(w.Full, st.Own + own); st.Familiar = Math.Min(w.Full, st.Familiar + pet);
        if (step == Step.Trick) sum += (reach - 1) * (w.TrickLeast + (w.TrickMost - w.TrickLeast) * (tp - 100) / 150);
        if (step == Step.Finisher) sum += (enemies - 1) * w.FinisherPotency;
    }
    return sum;
}

// The rule before the plan (A886, A889): the axes at 100 TP, Trick after them, refills only for a chain or full stacks.
static Step Old(in State s, in Rules p, bool hold)
{
    var rg = p.RallyBase + p.RallyEach * s.Mastered; var cg = p.CheerBase + p.CheerEach * s.Natural;
    var heart = s.Heart != BeastmasterTPPlan.NoHeart; var before = heart ? s.HeartLeft - 1 : 0;
    bool R(Step x, in State s, in Rules p) => BeastmasterTPPlan.Ready(s, x, p);
    if (before > 0)
    {
        bool ti = s.TrickIn < before, ai = s.AxeIn < before;
        if (!((ti && s.Familiar >= 100) || (ai && s.Own >= 100)))
        {
            if (ti && s.Familiar + cg >= 100 && R(Step.RallyingCheer, s, p)) return Step.RallyingCheer;
            if (ai && s.Own + rg >= 100 && R(Step.Rally, s, p)) return Step.Rally;
        }
    }
    if (R(Step.Rally, s, p) && s.Mastered == 3 && (p.HasFinisher ? s.Glow : s.Own + rg <= 250)) return Step.Rally;
    if (R(Step.RallyingCheer, s, p) && s.Natural == 3 && s.Familiar + cg <= 250) return Step.RallyingCheer;
    if (s.Glow && R(Step.Finisher, s, p)) return Step.Finisher;
    bool M = s.Mastered == 3, N = s.Natural == 3;
    if (!hold && (N || !M))
    {
        if (s.Own >= 100 && R(Step.Trick, s, p)) return Step.Trick;
        if (heart && R(Step.Axe, s, p)) return Step.Axe;
    }
    if (M || !N || hold)
    {
        if (s.Familiar >= 100 && !hold && R(Step.Axe, s, p)) return Step.Axe;
        if (!(hold && !heart && s.Familiar < 250) && heart && R(Step.Trick, s, p)) return Step.Trick;
    }
    return R(Step.Finisher, s, p) ? Step.Finisher : Step.Wait;
}

delegate Step Rule(in State state, in Rules rules);
