using System;

// The scene and opening.json save these as numbers, so never change one.
// 9, 10 and 13 to 16 are in older saves, so don't use those again. The next new one is 18.
public enum CampTask
{
    FindCamp = 0,
    Unpack = 1,
    PitchTent = 2,
    BuildFire = 3,
    HangLantern = 4,
    WearBackpack = 5,
    Rest = 6,
    OpenTools = 7,
    CatchBug = 8,
    CatchMore = 11,
    LookUnderStones = 12,
    DigUp = 17
}

// What the compass points at while an objective is showing.
public enum CompassTarget { None, Camp, SupplyDrop }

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

// Every objective from the boat to the last stone, in order. Change the opening here.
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
                new() { task = CampTask.CatchBug, title = "Catch a bug", detail = "Click one. Your net comes out by itself." }
            } },
            new() { heading = "EXPLORE THE ISLAND", day = 2, objectives = new CampObjective[]
            {
                new() { task = CampTask.CatchMore, title = "Catch more bugs", goal = 3,
                    detail = "Check the tree trunks too." },
                new() { task = CampTask.DigUp, title = "Dig up a glowing crack",
                    detail = "Look among the trees, away from the path." }
            } },
            new() { heading = "LOOK A LITTLE CLOSER", day = 3, objectives = new CampObjective[]
            {
                new() { task = CampTask.LookUnderStones, title = "Look under stones", goal = 5,
                    detail = "Try the ones on patches of dirt." }
            } }
        };
    }
}
