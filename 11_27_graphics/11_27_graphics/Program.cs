using System;

/*
예외처리(try , catch)
- 프로그램이 크래시 날 예외를 방어
- try : 예외가 발생할 가능성이 있는 코드
- catch : 예외가 발생했을 때 실행할 코드


class Program
{
    static void Main(string[] args)
    {
        int[] arr = new int[3];

        try
        {
            Console.WriteLine(arr[4]);
            // 로그인 모형
        }
        catch(Exception e)
        {
            Console.WriteLine(e);
            // 실행시 동작(실행 UI 띄워주기)
        }
        finally
        {
            Console.WriteLine("finally 실행");
        }

        Console.WriteLine("프로그램 끝");
    }
}

*/

// 인덱서
// 클래스를 배열처럼 사용할 수 있게 해주는 문법
// int만 받을 수 있는게 아니라 다양한 타입을 직접 지정할 수 있음

class Program
{
    static void Main(string[] args)
    {
        Inventory inventory = new ();

        inventory.Add(new Item("대검", 1));
        inventory.Add(new Item("검", 2));
        inventory.Add(new Item("쌍검", 3));
        inventory.Add(new Item("몽둥이", 4));

        // Item item = inventory[2];
        Item item = inventory["쌍검"];
        item.PrintInfo();
        // Console.WriteLine(item.Name);

    }
}
