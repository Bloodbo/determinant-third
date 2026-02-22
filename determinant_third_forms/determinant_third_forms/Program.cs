int[,] determinant = new int[3, 3];
long formula_determinant = 0;
bool isValid = false;
bool verify_max = false;
bool verify_min = false;
Console.WriteLine("программа создана для подсчета определителя третьего порядка");
Console.WriteLine("Введите 1 если хотите чтобы матрица заполнилась случайными числами\nвведите 2 если хотите чтобы матрицу заполнили вы вручную");
string choice = Console.ReadLine();
if(int.TryParse(choice, out int verified_choice))
{
	isValid = true;
}
else
{
	Console.WriteLine("вы ввели в неправильном формате число!");
	isValid = false;
	return;
}
if (isValid == true)
{
	switch (verified_choice)
	{
		case 1:
			{
				Random random = new Random();
				Console.WriteLine("Введите ОТ скольки будет заполнена матрица = ");
				string min = Console.ReadLine();
				Console.WriteLine("Введите ДО скольки будет заполнена матрица = ");
				string max = Console.ReadLine();
				if (int.TryParse(max,out int verified_max))
				{
					verify_max = true;
				}
				if(int.TryParse(min,out int verified_min))
				{
					verify_min = true;
				}
				if (verified_min >= verified_max)
				{
					Console.WriteLine("Минимальное значение должно быть меньше максимального!");
					return;
				}
				if (verify_max == true && verify_min == true)
				{
					for (int i = 0; i < 3; i++)
					{
						for (int j = 0; j < 3; j++)
						{
							determinant[i, j] = random.Next(verified_min, verified_max + 1);
						}
					}
					for (int i = 0; i < 3; i++)
					{
						for (int j = 0; j < 3; j++)
						{
							Console.Write($"{determinant[i, j]}\t");
						}
						Console.WriteLine();
					}
				}
				else
				{
					Console.WriteLine("Вы ввели макс и мин в неправильном формате");
					isValid= false;
					return;
				}
				break;
			}
		case 2:
			{
				Console.WriteLine("вы выбрали чтобы вы заполнили сами определитель...");
				Console.WriteLine("Нажмите любую клавишу для продолжение...");
				Console.ReadKey();
				for (int i = 0; i < 3; i++)
				{
					for (int j = 0; j < 3; j++)
					{
						Console.WriteLine($"введите элемент двумерного массива строка {i} и столбец {j} = ");
						determinant[i, j] = int.Parse(Console.ReadLine());
					}
				}
				Console.WriteLine("Ваша матрица выглядит так:");
				for (int i = 0; i < 3; i++)
				{
					for (int j = 0; j < 3; j++)
					{
						Console.Write($"{determinant[i, j]}\t");
					}
					Console.WriteLine();
				}
				break;
			}
		default:
			{
				Console.WriteLine("вы ввели не существующий вариант");
				break;
			}
	}
	formula_determinant = (determinant[0, 0] * determinant[1, 1] * determinant[2, 2]) + (determinant[0, 1] * determinant[1, 2] * determinant[2, 0]) + (determinant[1, 0] * determinant[2, 1] * determinant[0, 2]) - (determinant[2, 0] * determinant[1, 1] * determinant[0, 2]) - (determinant[1, 0] * determinant[0, 1] * determinant[2, 2]) - (determinant[2, 1] * determinant[1, 2] * determinant[0, 0]);
	Console.WriteLine($"{formula_determinant} - определитель матрицы");
	if (formula_determinant == 0)
	{
		Console.WriteLine($"матрица вырожденная т.к определитель = {formula_determinant} (НУЛЮ)");
	}
}