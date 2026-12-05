namespace is_lab1.net;
using LabExceptions;

public class CipherClass
{
	private readonly CaesarCipher _caesar;
	private readonly DoubleTranspositionCipher _dtc;

	public CipherClass(string keyString, string alphabet)
	{
		// числоЦезаря слово цифры
		var words = keyString.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		if (words.Length != 3) {
			throw new BadKeyException("Неправильный формат ключа! Ключ: " + keyString);
		}

		if (!byte.TryParse(words[0], out var caesarNum)) {
			var msg = "Неправильный формат ключа! Ожидалось число, получено: " + words[0];
			throw new BadKeyException(msg);
		}

		_caesar = new CaesarCipher(caesarNum, alphabet);
		_dtc = new DoubleTranspositionCipher(words[1], words[2]);
	}


	/// <exception cref="BadTextException">При символах, отсутствующих в алфавите</exception>
	public string EncryptDoubleTransposition (string plaintext)
	{
		return _dtc.Encrypt(plaintext);
	}

	public string DecryptDoubleTransposition (string ciphertext)
	{
		return _dtc.Decrypt(ciphertext);
	}

	public string EncryptCaesar (string plaintext)
	{
		return _caesar.Encrypt(plaintext);
	}

	public string DecryptCaesar (string ciphertext)
	{
		return _caesar.Decrypt(ciphertext);
	}
}
