namespace is_lab1.net;

using System.Linq;
using System.Text;

public class DoubleTranspositionCipher
{
	public bool PrintIntermediate = true;
	
	private const char PaddingChar = '_';

	private readonly int[] _columnPermutation;
	private readonly int[] _rowPermutation;

	private int Rows => _rowPermutation.Length;
	private int Cols => _columnPermutation.Length;
	private int BlockSize => Rows * Cols;

	/// <param name="columnKey">Ключ для перестановки столбцов.</param>
	/// <param name="rowKey">Ключ для перестановки строк.</param>
	/// <exception cref="ArgumentException">Неправильный ключ</exception>
	public DoubleTranspositionCipher (string columnKey, string rowKey)
	{
		if (string.IsNullOrEmpty(columnKey)) {
			throw new ArgumentException("Ключ столбцов не может быть пустым.", nameof(columnKey));
		}

		if (string.IsNullOrEmpty(rowKey)) {
			throw new ArgumentException("Ключ строк не может быть пустым.", nameof(rowKey));
		}

		columnKey = columnKey.ToUpper();

		var uniqColumnKeyCount = columnKey.Distinct().Count();
		var uniqRowKeyCount = rowKey.Distinct().Count();

		if (uniqColumnKeyCount != columnKey.Length) {
			throw new ArgumentException("Ключ содержит повторяющиеся символы!", nameof(columnKey));
		}
		if (uniqRowKeyCount != rowKey.Length) {
			throw new ArgumentException("Ключ содержит повторяющиеся символы!", nameof(rowKey));
		}

		_columnPermutation = GetPermutation(columnKey);
		_rowPermutation = NumArrayFromString(rowKey);
	}

	/// <summary>
	/// Шифрование методом двойной перестановки по ключу.
	/// </summary>
	/// <param name="plainText">Открытый текст.</param>
	public string Encrypt (string plainText)
	{
		if (string.IsNullOrWhiteSpace(plainText)) {
			throw new ArgumentNullException(nameof(plainText));
		}

		// Дополняем текст до целого числа блоков.
		int remainder = plainText.Length % BlockSize;
		if (remainder != 0) {
			plainText += new string(PaddingChar, BlockSize - remainder);
		}

		var result = new StringBuilder(plainText.Length);

		for (int offset = 0; offset < plainText.Length; offset += BlockSize) {

			var table = StringToTableEncrypt(plainText, offset);

			var afterColumnPermutation = ColumnPermutation(table);

			// TODO: сделать вывод промежуточных значений после перестановки по столбцам

			var afterRowPermutation = RowPermutation(afterColumnPermutation);

			// TODO: сделать вывод промежуточных значений после перестановки по строкам

			result.Append(TableToStringEncrypt(afterRowPermutation));
		}

		return result.ToString();
	}

	private StringBuilder TableToStringEncrypt (char[,] afterRowPermutation)
	{
		var sb = new StringBuilder (BlockSize);
		// 4. Считывание шифртекста по столбцам.
		for (int c = 0; c < Cols; c++) {
			for (int r = 0; r < Rows; r++) {
				sb.Append(afterRowPermutation[r, c]);
			}
		}

		return sb;
	}

	private char[,] RowPermutation (char[,] afterColumnPermutation)
	{
		// 3. Перестановка строк по rowKey.
		char[,] newTable = new char[Rows, Cols];
		for (int r = 0; r < Rows; r++) {
			for (int c = 0; c < Cols; c++) {
				newTable[r, c] = afterColumnPermutation[_rowPermutation[r], c];
			}
		}

		return newTable;
	}

	// Перестановка столбцов по columnKey.
	private char[,] ColumnPermutation (char[,] table)
	{
		char[,] newTable = new char[Rows, Cols];
		for (int r = 0; r < Rows; r++) {
			for (int c = 0; c < Cols; c++) {
				newTable[r, c] = table[r, _columnPermutation[c]];
			}
		}

		return newTable;
	}

	// Запись блока по строкам.
	private char[,] StringToTableEncrypt (string plainText, int offset)
	{
		int index = offset;
		char[,] table = new char[Rows, Cols];
		for (int r = 0; r < Rows; r++) {
			for (int c = 0; c < Cols; c++) {
				table[r, c] = plainText[index++];
			}
		}

		return table;
	}

	/// <summary>
	/// Расшифрование методом двойной перестановки по ключу.
	/// </summary>
	/// <param name="cipherText">Шифртекст.</param>
	public string Decrypt (string cipherText)
	{
		if (string.IsNullOrWhiteSpace(cipherText)) {
			throw new ArgumentNullException(nameof(cipherText));
		}

		if (cipherText.Length % BlockSize != 0) {
			throw new ArgumentException(
				$"Длина шифртекста ({cipherText.Length}) должна быть кратна размеру блока ({BlockSize}).",
				nameof(cipherText));
		}

		// TODO: сделать вывод промежуточных значений

		var result = new StringBuilder(cipherText.Length);

		for (int offset = 0; offset < cipherText.Length; offset += BlockSize) {

			var table = StringToTableDecrypt(cipherText, offset);

			var afterInverseRowPermutation = InverseRowPermutation(table);

			var originalTable = InverseColumnPermutation(afterInverseRowPermutation);

			result.Append(TableToStringDecrypt(originalTable));
		}

		return result.ToString().TrimEnd(PaddingChar);
	}

	private StringBuilder TableToStringDecrypt (char[,] originalTable)
	{
		var sb = new StringBuilder(BlockSize);
		// 4. Считывание открытого текста по строкам.
		for (int r = 0; r < Rows; r++) {
			for (int c = 0; c < Cols; c++) {
				sb.Append(originalTable[r, c]);
			}
		}

		return sb;
	}

	private char[,] InverseColumnPermutation (char[,] afterInverseRowPermutation)
	{
		// 3. Обратная перестановка столбцов.
		char[,] originalTable = new char[Rows, Cols];
		for (int r = 0; r < Rows; r++) {
			for (int c = 0; c < Cols; c++) {
				originalTable[r, _columnPermutation[c]] = afterInverseRowPermutation[r, c];
			}
		}

		return originalTable;
	}

	// 2. Обратная перестановка строк.
	private char[,] InverseRowPermutation (char[,] table)
	{
		char[,] newTable = new char[Rows, Cols];
		for (int r = 0; r < Rows; r++) {
			for (int c = 0; c < Cols; c++) {
				newTable[_rowPermutation[r], c] = table[r, c];
			}
		}

		return newTable;
	}

	private char[,] StringToTableDecrypt (string cipherText, int offset)
	{
		// 1. Запись шифртекста по столбцам.
		int index = offset;
		char[,] table = new char[Rows, Cols];
		for (int c = 0; c < Cols; c++) {
			for (int r = 0; r < Rows; r++) {
				table[r, c] = cipherText[index++];
			}
		}

		return table;
	}

	// Возвращает перестановку индексов по ключу.
	private static int[] GetPermutation (string key) =>
	[
		.. key
			.Select((ch, index) => new { ch, index })
			.OrderBy(x => x.ch)
			.Select(x => x.index)
	];

	private static int[] NumArrayFromString (IEnumerable<char> str)
		=> str.Any(c => !char.IsAsciiDigit(c))
			? throw new ArgumentException("Ключ строк содержит символы, отличные от чисел", nameof(str))
			: [.. str.Select(c => (int)char.GetNumericValue(c) - 1)];
}