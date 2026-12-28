using UnityEngine;

// Each animal is a set of bones that builds one skeleton.
public enum BoneAnimal { Stag, Bear }

// One stroke of a bone: a line that can bend, with its own thickness at each end.
public sealed class BonePart
{
    // Places on the skeleton picture, from the bottom left. See BoneBook for its size.
    public Vector2[] line;
    public float startWidth;
    public float endWidth;
    // On the far side of the animal, so it's drawn darker.
    public bool far;
    // A dark gap, such as an eye socket.
    public bool hole;
}

// Everything that makes one bone different from another. The full list is in BoneBook.
public sealed class BoneType
{
    // Saved in the collection log, so never change an id once the bone is in the game.
    public string id;
    public string name;
    public string about;
    public BoneAnimal animal;
    // In centimetres.
    public float length;
    // The same strokes make the card, the skeleton and the model that pops out of the ground.
    public BonePart[] parts;
}
