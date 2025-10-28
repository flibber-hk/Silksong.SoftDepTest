namespace SoftDepTest;

// This class is a bridge between the plugin and the dependent
public class IntermediateClass
{
    public static void Activate()
    {
        DependentClass.Activate();
    }
}

// This class needs benchwarp, so the plugin can't know about it
public class DependentClass
{
    public static void Activate()
    {
        dummyField = new(new("a", "b"), new("c", "d"));
    }

    private static Benchwarp.Data.Gate dummyField = new(new("e", "f"), new("g", "h"), new("i", "j"));
}
