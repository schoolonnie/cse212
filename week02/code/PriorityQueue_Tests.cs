using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Create a priority queue and add the following items in this order: (diamond, 7), (potato, 2), (fish, 4), (stick, 1), (battery, 4).  Dequeue all items until the queue is empty.
    // Expected Result: diamond, fish, battery, potato, stick
    // Defect(s) Found: The order of items returned was not correct. Expected fish, but got diamond.
    public void TestPriorityQueue_1()
    {
        var diamond = new PriorityItem("diamond", 7);
        var potato = new PriorityItem("potato", 2);
        var fish = new PriorityItem("fish", 4);
        var stick = new PriorityItem("stick", 1);
        var battery = new PriorityItem("battery", 4);

        string[] expectedResult = new string[] { diamond.Value, fish.Value, battery.Value, potato.Value, stick.Value };

        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue(diamond.Value, diamond.Priority);
        priorityQueue.Enqueue(potato.Value, potato.Priority);
        priorityQueue.Enqueue(fish.Value, fish.Priority);
        priorityQueue.Enqueue(stick.Value, stick.Priority);
        priorityQueue.Enqueue(battery.Value, battery.Priority);

        int i = 0;
        while (priorityQueue.ToString() != "[]")
        {
            if (i >= expectedResult.Length)
            {
                Assert.Fail("Queue should have ran out of items by now.");
            }

            var item = priorityQueue.Dequeue();
            Assert.AreEqual(expectedResult[i], item);
            i++;
        }
    }

    [TestMethod]
    // Scenario: Create a priority queue and add the following items in this order: (diamond, 7), (potato, 2), (fish, 4), (stick, 1), (battery, 4).  Dequeue two items.  Add the following items: (gold, 5), (silver, 6), (leaf, 2). Dequeue all items until the queue is empty.
    // Expected Result: diamond, fish, silver, gold, battery, potato, leaf, stick
    // Defect(s) Found: The order of items returned was not correct. Expected fish, but got diamond.
    public void TestPriorityQueue_2()
    {
        var diamond = new PriorityItem("diamond", 7);
        var potato = new PriorityItem("potato", 2);
        var fish = new PriorityItem("fish", 4);
        var stick = new PriorityItem("stick", 1);
        var battery = new PriorityItem("battery", 4);
        var gold = new PriorityItem("gold", 5);
        var silver = new PriorityItem("silver", 6);
        var leaf = new PriorityItem("leaf", 2);

        // we will compare the first two dequeued values separately, then verify the rest
        string[] expectedRemainder = new string[] { silver.Value, gold.Value, battery.Value, potato.Value, leaf.Value, stick.Value };

        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue(diamond.Value, diamond.Priority);
        priorityQueue.Enqueue(potato.Value, potato.Priority);
        priorityQueue.Enqueue(fish.Value, fish.Priority);
        priorityQueue.Enqueue(stick.Value, stick.Priority);
        priorityQueue.Enqueue(battery.Value, battery.Priority);

        Assert.AreEqual(diamond.Value, priorityQueue.Dequeue());
        Assert.AreEqual(fish.Value, priorityQueue.Dequeue());

        priorityQueue.Enqueue(gold.Value, gold.Priority);
        priorityQueue.Enqueue(silver.Value, silver.Priority);
        priorityQueue.Enqueue(leaf.Value, leaf.Priority);

        int i = 0;
        while (priorityQueue.ToString() != "[]")
        {
            if (i >= expectedRemainder.Length)
            {
                Assert.Fail("Queue should have ran out of items by now.");
            }

            var item = priorityQueue.Dequeue();
            Assert.AreEqual(expectedRemainder[i], item);
            i++;
        }
    }

    [TestMethod]
    // Scenario: empty queue, try to dequeue an item
    // Expected Result: exception should be thrown with appropriate error message.
    // Defect(s) Found: none, test passed
    public void TestPriorityQueue_3()
    {
        var priorityQueue = new PriorityQueue();
        Assert.ThrowsException<InvalidOperationException>(() => priorityQueue.Dequeue());
    }
}