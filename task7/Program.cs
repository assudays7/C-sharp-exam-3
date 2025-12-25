



List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
List<int> list2 = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};



var aMax = list.Max();

System.Console.WriteLine("max: " + aMax );

var a = ListList(list, list2);

foreach (var item in a)
{
    System.Console.Write(item + " ");   
}

List<int> ListList (List<int> arr, List<int>arr2)
{
    return arr.Concat(arr2).Distinct().ToList();
}
System.Console.WriteLine();

list.Sort();

// var w = 0;

// foreach (var item in a)
// {
//      if (item < 0)
//     {
//         item = w;
//     }
//     else
// }


foreach (var item in a)
{

    if(item == item)
    {
        continue;
    }

    if (item < 0)
    {
       var item = 0 ;
    }

    else
    {
        System.Console.WriteLine(item + " ");
    }
    System.Console.WriteLine(item + " ");

}

// var a = list.Remove;




