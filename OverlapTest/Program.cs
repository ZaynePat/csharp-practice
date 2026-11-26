DateOnly existingIn = new DateOnly(2026, 12, 10);
DateOnly existingOut = new DateOnly(2026, 12, 15);

void Check(int newIn, int newOut, bool expected)
{
    bool result = Overlaps(existingIn, existingOut,
        new DateOnly(2026, 12, newIn), new DateOnly(2026, 12, newOut));
    Console.WriteLine($"{newIn} to {newOut}: {result} (expected {expected}) {(result == expected ? "OK" : "WRONG")}");
}

Check(15, 18, false);   // checks in the day the other leaves
Check(8, 10, false);    // leaves the day the other arrives
Check(12, 13, true);    // inside
Check(8, 12, true);     // overlaps the start
Check(14, 20, true);    // overlaps the end
Check(9, 16, true);     // contains the existing stay
Check(10, 15, true);    // identical

static bool Overlaps(DateOnly aIn, DateOnly aOut, DateOnly bIn, DateOnly bOut)
{
    // 1. bool aEndsBeforeBStarts = ...;   (aOut compared with bIn)
    bool aEndsBeforeBStarts = aOut <= bIn;
    // 2. bool bEndsBeforeAStarts = ...;   (bOut compared with aIn)
    bool bEndsBeforeAStarts = bOut <= aIn;
    // 3. return the opposite of "either of those is true"
    bool theyAreApart = aEndsBeforeBStarts || bEndsBeforeAStarts;

    return !theyAreApart;
}