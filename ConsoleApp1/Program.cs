Console.Write("Введiть iм'я та прiзвище: ");
string fullName = Console.ReadLine();

int spaceString = fullName.IndexOf(' ');

if (fullName[0] == fullName[spaceString + 1])
{
    Console.Write("Прiзвище починається на ту ж лiтеру, що i iм’я");
}
else
{
    Console.Write("Прiзвище не починається на ту ж лiтеру, що i iм’я");
}