using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructuresAndAlgorithms
{
        public static class SortingAlgorithms
        {
            public static void BubbleSort<T>(T[] array) where T : IComparable
            {
                int n = array.Length;

                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (array[j].CompareTo(array[j + 1]) > 0)
                        {
                            Swap(ref array[j], ref array[j + 1]);
                        }
                    }
                }
            }

            public static void SelectionSort<T>(T[] array) where T : IComparable
            {
                int n = array.Length;

                for (int i = 0; i < n - 1; i++)
                {
                    int minIndex = i;

                    for (int j = i + 1; j < n; j++)
                    {
                        if (array[j].CompareTo(array[minIndex]) < 0)
                        {
                            minIndex = j;
                        }
                    }

                    if (minIndex != i)
                    {
                        Swap(ref array[i], ref array[minIndex]);
                    }
                }
            }

            public static void InsertionSort<T>(T[] array) where T : IComparable
            {
                int n = array.Length;

                for (int i = 1; i < n; i++)
                {
                    T key = array[i];
                    int j = i - 1;

                    while (j >= 0 && array[j].CompareTo(key) > 0)
                    {
                        array[j + 1] = array[j];
                        j--;
                    }

                    array[j + 1] = key;
                }
            }

            public static void ShellSort<T>(T[] array) where T : IComparable
            {
                int n = array.Length;

                for (int gap = n / 2; gap > 0; gap /= 2)
                {
                    for (int i = gap; i < n; i++)
                    {
                        T temp = array[i];
                        int j;

                        for (j = i; j >= gap && array[j - gap].CompareTo(temp) > 0; j -= gap)
                        {
                            array[j] = array[j - gap];
                        }

                        array[j] = temp;
                    }
                }
            }

            public static void MergeSort<T>(T[] array) where T : IComparable
            {
                if (array.Length <= 1)
                    return;

                MergeSort(array, 0, array.Length - 1);
            }

            private static void MergeSort<T>(T[] array, int left, int right) where T : IComparable
            {
                if (left < right)
                {
                    int middle = (left + right) / 2;

                    MergeSort(array, left, middle);
                    MergeSort(array, middle + 1, right);
                    Merge(array, left, middle, right);
                }
            }

            private static void Merge<T>(T[] array, int left, int middle, int right) where T : IComparable
            {
                int n1 = middle - left + 1;
                int n2 = right - middle;

                T[] leftArray = new T[n1];
                T[] rightArray = new T[n2];

                Array.Copy(array, left, leftArray, 0, n1);
                Array.Copy(array, middle + 1, rightArray, 0, n2);

                int i = 0, j = 0, k = left;

                while (i < n1 && j < n2)
                {
                    if (leftArray[i].CompareTo(rightArray[j]) <= 0)
                    {
                        array[k++] = leftArray[i++];
                    }
                    else
                    {
                        array[k++] = rightArray[j++];
                    }
                }

                while (i < n1)
                    array[k++] = leftArray[i++];

                while (j < n2)
                    array[k++] = rightArray[j++];
            }

            public static void QuickSort<T>(T[] array) where T : IComparable
            {
                if (array.Length <= 1)
                    return;

                QuickSort(array, 0, array.Length - 1);
            }

            private static void QuickSort<T>(T[] array, int low, int high) where T : IComparable
            {
                if (low < high)
                {
                    int partitionIndex = Partition(array, low, high);
                    QuickSort(array, low, partitionIndex - 1);
                    QuickSort(array, partitionIndex + 1, high);
                }
            }

            private static int Partition<T>(T[] array, int low, int high) where T : IComparable
            {
                T pivot = array[high];
                int i = low - 1;

                for (int j = low; j < high; j++)
                {
                    if (array[j].CompareTo(pivot) <= 0)
                    {
                        i++;
                        Swap(ref array[i], ref array[j]);
                    }
                }

                Swap(ref array[i + 1], ref array[high]);
                return i + 1;
            }

            private static void Swap<T>(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }
        }
 }

