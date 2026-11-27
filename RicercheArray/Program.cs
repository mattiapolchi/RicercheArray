int[] v = new int[4];
int x;
int j = 0;

int ricerca;
int contaOcc = 0;

bool found = false;

string msg = "Il Valore Non è Contenuto nell'Array";

// Input Tipo Ricerca
Console.Write("Inserisci Il Tipo di Ricerca da Utilizzare ( da 1 a 4 ): ");
ricerca = Convert.ToInt32(Console.ReadLine());

// Input Valore da Cercare
Console.Write("Inserisci Il Numero da Cercare: ");
x = Convert.ToInt32(Console.ReadLine());

// Inizializzazione Array
for (int i = 0; i < v.Length; i++)
{
    Console.Write($"Inserisci il Valore {i}: ");
    v[i] = Convert.ToInt32(Console.ReadLine());
}

// Condizione Tipo Ricerca
switch (ricerca)
{
    case 1: // Ricerca Tipo 1

        do
        {
            if (v[j] == x) // Se ho trovato il Valore nell'Array
            {
                found = true;
                msg = "Il Valore è Contenuto nell'Array";
            }
            j++; // Incremento
            // Rimane nel Ciclo mentre non è trovato e mentre j è minore della lunghezza dell'array
        } while (found == false && j < v.Length);

        // Output
        Console.WriteLine(msg);
        break;

    case 2: // Ricerca Tipo 2

        for (j = 0; j < v.Length; j++) // Ciclo Scorro tutto l'Array
        {
            if (v[j] == x) // Se trovo una occorrenza
            {
                contaOcc++; // Incremento
            }
        }

        // Output
        Console.WriteLine($"Il Numero è Contenuto nell'Array {contaOcc} Volte");
        break;

    case 3: // Ricerca Tipo 3

        do
        {
            if (v[j] == x) // Se ho trovato il Valore nell'Array
            {
                found = true;
                msg = $"La Prima Occorrenza del Valore nell'Array è alla Posizione {j}";
            }
            j++; // Incremento
            // Rimane nel Ciclo mentre non è trovato e mentre j è minore della lunghezza dell'array
        } while (found == false && j < v.Length);

        // Output
        Console.WriteLine(msg);
        break;

    case 4: // Ricerca Tipo 4

        for (j = 0; j < v.Length; j++) // Ciclo Scorro tutto l'Array
        {
            if (v[j] == x) // Se trovo un Valore nell'Array
            {
                // Output
                msg = $"Posizione {j}";
                Console.WriteLine(msg);
            }
        }
        break;
}