using System.Collections;
using System.Collections.Generic;

namespace ConsoleApp17
{
    internal class Program
    {
        #region q 2
        public static void ReverseArray(ArrayList list)
        {
            int left = 0, right = list.Count - 1;

            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
        #endregion
        #region q 5

        public static Queue<T> ReverseQueueUsingStack<T>(Queue<T> InputQueue)
        {
            Stack<T> TempStack = new Stack<T>();


            while (InputQueue.Count > 0)
            {
                TempStack.Push(InputQueue.Dequeue());
            }


            while (TempStack.Count > 0)
            {
                InputQueue.Enqueue(TempStack.Pop());
            }

            return InputQueue;
        }

        #endregion
        #region q 6
        static bool ArePair(char Open, char Close)
        {
            if (Open == '(' && Close == ')')
                return true;
            else if (Open == '{' && Close == '}')
                return true;
            else if (Open == '[' && Close == ']')
                return true;
            return false;
        }
        static bool AreBalanced(string Exp)
        {
            Stack<char> stack = new Stack<char>();

            int Length = Exp.Length;

            for (int i = 0; i < Length; i++)
            {
                if (Exp[i] == '(' || Exp[i] == '{' || Exp[i] == '[')
                    stack.Push(Exp[i]);
                else if (Exp[i] == ')' || Exp[i] == '}' || Exp[i] == ']')
                {
                    if (stack.Count == 0 || !ArePair(stack.Peek(), Exp[i]))
                        return false;
                    else
                        stack.Pop();
                }
            }

            return stack.Count == 0 ? true : false;
        }
        #endregion
        #region q 7
        static int[] RemoveDuplicates(ref int[] array)
        {
            if (array.Length == 0)
                return array;

            Array.Sort(array);

            int[] tempArray = new int[array.Length];
            int Count = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (i == 0 || array[i] != array[i - 1])
                {
                    tempArray[Count] = array[i];
                    Count++;
                }
            }

            int[] resultArray = new int[Count];
            Array.Copy(tempArray, resultArray, Count);

            return resultArray;
        }

        static void RemoveDuplicatesV02<T>(ref T[] Array)
        {
            int n = Array.Length;

            HashSet<T> values = new HashSet<T>();

            for (int i = 0; i < n; i++)
            {
                values.Add(Array[i]);
            }

            Array = values.ToArray();

        }
        #endregion
        #region q 8

       public static void ReverseOddNumbers(ArrayList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if ((int?)list[i] % 2 != 0)
                    list.RemoveAt(i);
            }
        }

        #endregion
        #region q 10

       public static void SearchTargetInStack(Stack<int> stack, int target)
        {
            bool flag = false;
            int Count = 0;

            foreach (var item in stack)
            {
                if (item == target)
                {
                    flag = true;
                    break;
                }
                Count++;
            }

            if (flag)
                Console.WriteLine($"Target was found successfully and the count = {Count} ");
            else
                Console.WriteLine("Target Not Found");
        }

        #endregion
        
        #region q 12

       public static ArrayList FindSubArray(ArrayList arrayList, int targetSum)
        {
            ArrayList Result = new ArrayList();

            int sum = 0;
            int StartIndex = 0;

            for (int endIndex = 0; endIndex < arrayList.Count; endIndex++)
            {
                sum += (int)arrayList[endIndex];

                while (sum > targetSum && StartIndex <= endIndex)
                {
                    sum -= (int)arrayList[StartIndex];
                    StartIndex++;
                }

                if (sum == targetSum)
                {
                    Result = new ArrayList(arrayList.GetRange(StartIndex, endIndex - StartIndex + 1));
                    break;
                }

            }
            return Result;
        }

        #endregion
        #region q 13

        public static void ReverseKElements(Queue<int> queue, int K)
        {
            if (K <= 0 || K >= queue.Count)
                throw new ArgumentException("Invalid Value Of K, K Must Be Less Than Queue Size and Must Be Poistive");

            Stack<int> stack = new Stack<int>();


            for (int i = 0; i < K; i++)
            {
                stack.Push(queue.Dequeue());
            }


            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }


            for (int i = 0; i < queue.Count - K; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }


        }

        #endregion
        static void Main(string[] args)
        {
            #region q 2
            //ArrayList arrayList = new ArrayList() { 1, 2, 3, 4, 5 };
            //Console.WriteLine("Array Before Reverse: ");

            //foreach (var i in arrayList)
            //    Console.Write($"{i} ");

            //Console.WriteLine();

            //ReverseArray(arrayList);

            //Console.WriteLine("Array After Reverse: ");

            //foreach (var i in arrayList)
            //    Console.Write($"{i} ");



            #endregion
            #region q 3
            //int Size, NumOfQuerries;

            //do
            //{
            //    Console.Write("Enter Size Of Array: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);

            //do
            //{
            //    Console.Write("Enter Size Of Number Of Querries: ");

            //} while (!int.TryParse(Console.ReadLine(), out NumOfQuerries) || NumOfQuerries <= 0);

            //int[] Numbers = new int[Size];

            //Console.WriteLine("Enter Elements Of Array: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Numbers[i]));
            //}

            //int[] Querries = new int[NumOfQuerries];

            //Console.WriteLine("Enter Elements Of Queries: ");

            //for (int i = 0; i < NumOfQuerries; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Query {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Querries[i]));
            //}

            //Console.Clear();

            //for (int i = 0; i < Querries.Length; i++)
            //{
            //    int Count = 0;

            //    for (int j = 0; j < Numbers.Length; j++)
            //    {
            //        if (Numbers[j] > Querries[i])
            //            Count++;
            //    }

            //    Console.WriteLine($"Number Of elments greater Than ({Querries[i]} is {Count})");
            //}


            #endregion
            #region q 4

            //int Size;

            //do
            //{
            //    Console.Write("Enter Size Of Array: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //int[] Numbers = new int[Size];

            //Console.WriteLine("Enter Elements Of Array: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Numbers[i]));
            //}

            //Console.Clear();

            //bool IsPalindrome = true;

            //for (int i = 0; i < Numbers.Length / 2; i++)
            //{
            //    if (Numbers[i] != Numbers[Numbers.Length - i - 1])
            //    {
            //        IsPalindrome = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(IsPalindrome ? "YES" : "NO");
            #endregion
            #region q 5



            //int Size, Element;

            //do
            //{
            //    Console.Write("Enter Size Of Queue: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //Queue<int> InputQueue = new Queue<int>();

            //Console.WriteLine("Enter Elements Of Queue: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Element));
            //    InputQueue.Enqueue(Element);
            //}

            //Console.Clear();

            //foreach (int num in InputQueue)
            //    Console.WriteLine(num);

            //Console.WriteLine(" QUEUE After Reversed ");

            //ReverseQueueUsingStack(InputQueue);

            //foreach (int num in InputQueue)
            //    Console.WriteLine(num);


            //#endregion
            //#region q 6

            //string Experssion;

            //do
            //{
            //    Console.WriteLine("Enter An Experssion ");
            //    Experssion = Console.ReadLine() ?? "";
            //} while (string.IsNullOrWhiteSpace(Experssion));

            //if (AreBalanced(Experssion))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");

            #endregion
            #region q 6
            //string Experssion;

            //do
            //{
            //    Console.WriteLine("Enter An Experssion ");
            //    Experssion = Console.ReadLine() ?? "";
            //} while (string.IsNullOrWhiteSpace(Experssion));

            //if (AreBalanced(Experssion))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");




            #endregion
            #region q 7
            //int Size;

            //do
            //{
            //    Console.Write("Enter Size Of Array: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //int[] Numbers = new int[Size];

            //Console.WriteLine("Enter Elements Of Array: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Numbers[i]));
            //}

            //Console.Clear();

            //foreach(int num in Numbers)
            //    Console.WriteLine(num);

            //Console.WriteLine(" After Removing Duplicates ");
            //// int[] array =  RemoveDuplicates(ref Numbers);


            //RemoveDuplicatesV02(ref Numbers);

            //foreach (int num in Numbers)
            //    Console.WriteLine(num);

            #endregion
            #region q 8

            //do
            //{
            //    Console.Write("Enter Size Of Array: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //ArrayList Numbers = new ArrayList();

            //Console.WriteLine("Enter Elements Of Array: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Element));
            //    Numbers.Add(Element);
            //}

            //Console.Clear();

            //ReverseOddNumbers(Numbers);

            //foreach(int num in Numbers)
            //    Console.WriteLine(num);

            #endregion
            #region q 9


            //int Size;

            //do
            //{
            //    Console.Write("Enter Size Of Queue: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //Queue<object> queue = new Queue<object>();

            //Console.WriteLine("Enter Elemnts Of Queue");

            //for (int i = 0; i < Size; i++)
            //{
            //    object Element;

            //    do
            //    {
            //        Console.Write($"Element {i+1}: ");
            //        Element = Console.ReadLine() ?? "";

            //    } while (string.IsNullOrWhiteSpace((string)Element));
            //    queue.Enqueue(Element);
            //}

            //Console.Clear();

            //foreach (object Element in queue)
            //    Console.WriteLine(Element);

            #endregion
            #region Question 10



            //int Size, Element, Target;

            //do
            //{
            //    Console.Write("Enter Number Of Elements: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //Stack<int> stack = new Stack<int>();

            //Console.WriteLine("Enter Elements Of STACK: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Element));
            //    stack.Push(Element);
            //}


            //do
            //{
            //    Console.Write("Enter The Target To Search For it in The STACK:  ");

            //} while (!int.TryParse(Console.ReadLine(), out Target) );

            //Console.Clear();

            //SearchTargetInStack(stack, Target);





            #endregion

            #region q12


            //int Size, Element, TargetSum;

            //do
            //{
            //    Console.Write("Enter Number Of Elemts: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //ArrayList Numbers = new ArrayList();

            //Console.WriteLine("Enter Elements Of Array: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Element));
            //    Numbers.Add(Element);
            //}

            //do
            //{
            //    Console.Write("Enter The Target Sum: ");

            //} while (!int.TryParse(Console.ReadLine(), out TargetSum));



            //ArrayList Result = FindSubArray(Numbers , TargetSum);

            //Console.Write("The SubArray: ");
            //foreach (int item in Result)
            //    Console.Write(item + " ");


            #endregion
            #region Question 13


            //int Size, Element , K;

            //do
            //{
            //    Console.Write("Enter Size Of Queue: ");

            //} while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            //Queue<int> queue = new Queue<int>();

            //Console.WriteLine("Enter Elements Of Queue: ");

            //for (int i = 0; i < Size; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Element {i + 1}: ");

            //    } while (!int.TryParse(Console.ReadLine(), out Element));
            //    queue.Enqueue(Element);
            //}

            //do
            //{
            //    Console.Write("Enter The K Value: ");

            //} while (!int.TryParse(Console.ReadLine(), out K) );

            //Console.Clear();

            //ReverseKElements(queue , K);

            //Console.Write($"Queue After Reversing First {K} Elements: ");
            //foreach (int item in queue)
            //    Console.Write(item + " ");
            //Console.WriteLine();

            #endregion

        }
    }
    }

