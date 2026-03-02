public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // TODO Problem 1 Start
        // Remember: Using comments in your program, write down your process for solving this problem
        // step by step before you write the code. The plan should be clear enough that it could
        // be implemented by another person.

        // Step 1 - create an array of doubles with the given length variable
        // Step 2 - loop through each index of the array and set it to be (number * (index + 1))
        // Step 3 - return the array
        // Step 4 - WOOHOO!

        double[] multiples = new double[length];
        for (int i = 0; i < length; i++)
        {
            multiples[i] = number * (i + 1);
        }
        return multiples;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // TODO Problem 2 Start
        // Step 1 - create new list to hold rotated values
        // Step 2 - loop through the data list starting at (data.Count - amount) and add values to new list
        // Step 3 - loop through the data list starting at 0 and ending at (data.Count - amount) and add values to new list
        // Step 4 - clear and replace values in data with rotated list
        // Step 5 - WOOHOO!

        List<int> rotated = new List<int>();
        for (int i = data.Count - amount; i < data.Count; i++)
        {
            rotated.Add(data[i]);
        }
        for (int i = 0; i < data.Count - amount; i++)
        {
            rotated.Add(data[i]);
        }
        data.Clear();
        data.AddRange(rotated);
    }
}
