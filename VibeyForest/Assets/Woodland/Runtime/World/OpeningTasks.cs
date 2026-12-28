using System;

// The scene saves these as numbers, so only ever add new ones to the end.
public enum CampTask
{
    FindCamp, Unpack, PitchTent, BuildFire, HangLantern,
    WearBackpack, Rest, OpenTools,
    CatchBug, PackCrate,
    ReadLetter, CatchMore,
    LookUnderStones, PackMore,
    OpenLaptop, PlaceLaptop, UseLaptop,
    DigUp
}

// What the compass points at while an objective is showing.
public enum CompassTarget { None, Camp, SupplyDrop, Laptop }

public sealed class CampObjective
{
    public CampTask task;
    public string title;
    public string detail;
    // How many times it has to be done.
    public int goal = 1;
    public CompassTarget compass = CompassTarget.None;

    public int count;
    public float doneAt;

    public bool Done => count >= goal;
}

// Objectives on the same page are shown together. The next page waits until this one is finished.
public sealed class OpeningPage
{
    public string heading;
    // The page won't show before this day.
    public int day = 1;
    public CampObjective[] objectives;
}

// Every objective from the boat to the laptop, in order. Change the opening here.
public static class OpeningTasks
{
    public static OpeningPage[] Make()
    {
        return new OpeningPage[]
        {
            new() { heading = "OBJECTIVE", objectives = new CampObjective[]
            {
                new() { task = CampTask.WearBackpack, title = "Put on your backpack",
                    detail = "It's beside the boat. Hold left click." }
            } },
            new() { heading = "OBJECTIVE", objectives = new CampObjective[]
            {
                new() { task = CampTask.FindCamp, title = "Find a spot for camp",
                    detail = "Put your backpack down at the outline.", compass = CompassTarget.Camp }
            } },
            new() { heading = "OBJECTIVE", objectives = new CampObjective[]
            {
                new() { task = CampTask.Unpack, title = "Unpack your backpack",
                    detail = "Hold left click. Everything's wedged in tight." }
            } },
            new() { heading = "SET UP CAMP", objectives = new CampObjective[]
            {
                new() { task = CampTask.PitchTent, title = "Pitch the tent", detail = "Mind the bent pole." },
                new() { task = CampTask.BuildFire, title = "Build a fire",
                    detail = "The wood's only slightly damp." },
                new() { task = CampTask.HangLantern, title = "Hang the lantern", detail = "It'll be dark soon." }
            } },
            new() { heading = "OBJECTIVE", objectives = new CampObjective[]
            {
                new() { task = CampTask.Rest, title = "Get some rest",
                    detail = "Hold left click on the tent.", compass = CompassTarget.Camp }
            } },
            new() { heading = "SPECIAL DELIVERY", objectives = new CampObjective[]
            {
                new() { task = CampTask.OpenTools, title = "Open the supply crate",
                    detail = "Something is falling from the sky.", compass = CompassTarget.SupplyDrop }
            } },
            new() { heading = "FIRST FINDS", objectives = new CampObjective[]
            {
                new() { task = CampTask.CatchBug, title = "Catch a bug", detail = "Click one. Your net comes out by itself." },
                new() { task = CampTask.PackCrate, title = "Put it in the bug bin",
                    detail = "It's the wooden crate by the tent." }
            } },
            new() { heading = "EXPLORE THE ISLAND", day = 2, objectives = new CampObjective[]
            {
                new() { task = CampTask.ReadLetter, title = "Read your contact's letter",
                    detail = "It lies on the bug bin in the morning." },
                new() { task = CampTask.CatchMore, title = "Catch more bugs", goal = 3,
                    detail = "Check the tree trunks too." },
                new() { task = CampTask.DigUp, title = "Dig up a glowing crack",
                    detail = "Look among the trees, away from the path." }
            } },
            new() { heading = "LOOK A LITTLE CLOSER", day = 3, objectives = new CampObjective[]
            {
                new() { task = CampTask.LookUnderStones, title = "Look under stones", goal = 5,
                    detail = "Try the ones on patches of dirt." },
                new() { task = CampTask.PackMore, title = "Drop off more bugs", goal = 3,
                    detail = "Your contact can't get enough." }
            } },
            new() { heading = "SPECIAL DELIVERY", day = 4, objectives = new CampObjective[]
            {
                new() { task = CampTask.OpenLaptop, title = "Open the second crate",
                    detail = "This one says FRAGILE.", compass = CompassTarget.SupplyDrop }
            } },
            new() { heading = "OBJECTIVE", objectives = new CampObjective[]
            {
                new() { task = CampTask.PlaceLaptop, title = "Set up the laptop",
                    detail = "Hold left click at the outline in camp.", compass = CompassTarget.Laptop }
            } },
            new() { heading = "OBJECTIVE", objectives = new CampObjective[]
            {
                new() { task = CampTask.UseLaptop, title = "Take a look at the laptop",
                    detail = "Camp upgrades are ordered here." }
            } }
        };
    }
}
