/*
Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to target.
You may assume that each input would have exactly one solution, and you may not use the same element twice.
You can return the answer in any order.

Example 1:

Input: nums = [2,7,11,15], target = 9
Output: [0,1]
Explanation: Because nums[0] + nums[1] == 9, we return [0, 1].

Example 2:

Input: nums = [3,2,4], target = 6
Output: [1,2]

Example 3:

Input: nums = [3,3], target = 6
Output: [0,1]
*/


//Console.WriteLine("informe um array de inteiros");
//int[] nums = new int[];


List<int> nums = new List<int>();
int target = 0;
bool stop = false;

while (!stop)
{
    Console.Clear();
    Console.WriteLine("Informe um valor inteiro para a lista: ");
    nums.Add(Convert.ToInt32(Console.ReadLine()));

    Console.Write("\nLista atualizada: ");
    for (int i = 0; i < nums.Count; i++)
    {
        Console.Write(nums[i] + ", ");
    }

    Console.WriteLine("\nAdicionar mais valores: S/N");
    string confirma = Console.ReadLine().ToLower();
    if (confirma != "s")
    {
        stop = true;
    }
}

Console.WriteLine("Informe um valor para buscar a soma de dois na lista: ");
target = Convert.ToInt32((Console.ReadLine()));

int soma1 = 0;
int soma2 = 0;
for (int i = 0; i < nums.Count; i++)
{
    int sobra = target - nums[i];

    for (int j = 0; j < nums.Count; j++)
    {
        if (nums[j] == sobra)
        {
            soma2 = i;
            soma1 = j;
        }
    }
}

Console.Clear();
Console.Write("Lista: ");
for (int i = 0; i < nums.Count; i++)
{
    Console.Write(nums[i] + ", ");
}
Console.WriteLine("\nNumero alvo: " + target.ToString());
Console.WriteLine("Os valores cujo as somas resultam no numero alvo se encontram nos indices [" + soma1.ToString() + "], [" + soma2.ToString() + "].");
Console.ReadLine();



