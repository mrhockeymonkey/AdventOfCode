using System;

namespace Day2;

// repeating pattern of roygbv
abstract record Waypoint
{
    public abstract char Value {get;}
    public abstract Waypoint Next();
    public abstract Waypoint Previous();
    public static Waypoint From(char c) => c switch
    {
        'r' => new Red(),
        'o' => new Orange(),
        'y' => new Yellow(),
        'g' => new Green(),
        'b' => new Blue(),
        'v' => new Violet(),
        _ => throw new ArgumentOutOfRangeException()
    };
};

record Red : Waypoint
{
    public override char Value => 'r';

    public override Waypoint Next() => new Orange();
    public override Waypoint Previous() => new Violet();
}

record Orange : Waypoint
{
    public override char Value => 'o';
    public override Waypoint Next() => new Yellow();
    public override Waypoint Previous() => new Red();
}

record Yellow : Waypoint
{
    public override char Value => 'y';
    public override Waypoint Next() => new Green();
    public override Waypoint Previous() => new Orange();
}

record Green : Waypoint
{
    public override char Value => 'g';
    public override Waypoint Next() => new Blue();
    public override Waypoint Previous() => new Yellow();
}

record Blue : Waypoint
{
    public override char Value => 'b';
    public override Waypoint Next() => new Violet();
    public override Waypoint Previous() => new Green();
}

record Violet : Waypoint
{
    public override char Value => 'v';
    public override Waypoint Next() => new Red();
    public override Waypoint Previous() => new Blue();
}