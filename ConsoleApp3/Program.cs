int i = 0;
int pos;
int[] arr = new int[5] { 35, 50, 55, 77, 98 };
pos = 3;
for (i = pos - 1; i < 4; i++)
{
    arr[i] = arr[i + 1];
}
for (i = 0; i < 4; i++)
{
    Console.WriteLine(arr[i]);
}

