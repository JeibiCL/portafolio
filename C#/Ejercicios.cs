// Es primo

bool EsPrimo (int numero){
	if (numero < 2){
		return false;
	}
	else
	{
		for (int i = 2; i < numero; i++){
			if (numero % i == 0){
				return false;
			}
		}
		return true;
	}
	

}

// Sumar pares

int SumarPares (List<int> lista){
	int suma = 0;
	foreach (int n in lista){
		if ( n % 2 == 0){
			suma += n;
		}
	}
	return suma;
}

// Clases

public class Persona
{
	public string Nombre { get; set; }
	private int edad;
	public int Edad
	{
		get{return edad;}
		set
		{
			if (value < 0)
			{
				throw new Exception("La edad no puede ser negativa");
			}
			edad = value;
		}
	}

	void Saludar{
		Console.WriteLine("Hola, me llamo", self.Nombre)
	}
}

