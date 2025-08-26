using System;
using System.Collections.Generic;
using System.Text;

namespace TraductorBasico
{
    internal static class Program
    {
        // Glosarios base (clave insensible a mayúsculas/minúsculas)
        private static readonly Dictionary<string, string> EnEs =
            new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

        private static readonly Dictionary<string, string> EsEn =
            new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            CargarVocabularioInicial();

            // Bucle del menú principal
            while (true)
            {
                MostrarOpciones();
                var entrada = Console.ReadLine()?.Trim();

                switch (entrada)
                {
                    case "1":
                        EjecutarTraduccion();
                        break;
                    case "2":
                        RegistrarNuevaPalabra();
                        break;
                    case "0":
                        Console.WriteLine("Programa finalizado. ¡Gracias por usar el traductor!");
                        return;
                    default:
                        Console.WriteLine("Selección inválida. Intenta nuevamente.");
                        break;
                }

                Console.WriteLine(); // Separador visual entre acciones
            }
        }

        /// <summary>
        /// Llena los diccionarios con un conjunto de términos base.
        /// </summary>
        private static void CargarVocabularioInicial()
        {
            // EN -> ES
            EnEs["time"] = "tiempo";
            EnEs["person"] = "persona";
            EnEs["year"] = "año";
            EnEs["way"] = "camino";   // (sinónimos como "forma" se pueden añadir manualmente)
            EnEs["day"] = "día";
            EnEs["thing"] = "cosa";
            EnEs["man"] = "hombre";
            EnEs["world"] = "mundo";
            EnEs["life"] = "vida";
            EnEs["hand"] = "mano";
            EnEs["part"] = "parte";
            EnEs["child"] = "niño";
            EnEs["eye"] = "ojo";
            EnEs["woman"] = "mujer";
            EnEs["place"] = "lugar";
            EnEs["work"] = "trabajo";
            EnEs["week"] = "semana";
            EnEs["case"] = "caso";
            EnEs["point"] = "punto";
            EnEs["government"] = "gobierno";
            EnEs["company"] = "empresa";

            // ES -> EN (se deducen a partir del mapa anterior)
            foreach (var par in EnEs)
            {
                var esp = PrimerSinonimo(par.Value);
                if (!EsEn.ContainsKey(esp))
                    EsEn[esp] = par.Key;
            }
        }

        private static string PrimerSinonimo(string valor)
        {
            // Si en el futuro agregas "camino / forma", toma el primero como preferido
            var partes = valor.Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            return partes.Length > 0 ? partes[0] : valor;
        }

        private static void MostrarOpciones()
        {
            Console.WriteLine("=========== TRADUCTOR ===========");
            Console.WriteLine("1) Traducir una frase");
            Console.WriteLine("2) Agregar palabra al diccionario");
            Console.WriteLine("0) Salir");
            Console.Write("Elige una opción: ");
        }

        /// <summary>
        /// Pide dirección de traducción y procesa una frase.
        /// </summary>
        private static void EjecutarTraduccion()
        {
            Console.WriteLine("\nDirección de traducción:");
            Console.WriteLine("1) Español → Inglés");
            Console.WriteLine("2) Inglés → Español");
            Console.Write("Opción: ");
            var sentido = Console.ReadLine()?.Trim();

            Console.Write("Ingresa la frase: ");
            var texto = Console.ReadLine() ?? string.Empty;

            string resultado = sentido == "2"
                ? TraducirParcial(texto, EnEs) // EN -> ES
                : TraducirParcial(texto, EsEn); // ES -> EN

            Console.WriteLine("Resultado (solo palabras existentes en el diccionario se traducen):");
            Console.WriteLine(resultado);
        }

        /// <summary>
        /// Permite registrar una equivalencia en cualquiera de las dos direcciones.
        /// </summary>
        private static void RegistrarNuevaPalabra()
        {
            Console.WriteLine("\nAñadir par de traducción:");
            Console.WriteLine("1) Ingresar palabra en Español (se mapeará a Inglés)");
            Console.WriteLine("2) Ingresar palabra en Inglés (se mapeará a Español)");
            Console.Write("Opción: ");
            var op = Console.ReadLine()?.Trim();

            if (op == "1")
            {
                Console.Write("Español: ");
                var es = (Console.ReadLine() ?? "").Trim();
                Console.Write("Inglés: ");
                var en = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(es) || string.IsNullOrWhiteSpace(en))
                {
                    Console.WriteLine("No se agregó: hay campos vacíos.");
                    return;
                }

                EsEn[es] = en;
                EnEs[en] = es;
                Console.WriteLine($"Guardado: {es} ⇄ {en}");
            }
            else if (op == "2")
            {
                Console.Write("English: ");
                var en = (Console.ReadLine() ?? "").Trim();
                Console.Write("Español: ");
                var es = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(es) || string.IsNullOrWhiteSpace(en))
                {
                    Console.WriteLine("No se agregó: hay campos vacíos.");
                    return;
                }

                EnEs[en] = es;
                EsEn[es] = en;
                Console.WriteLine($"Guardado: {en} ⇄ {es}");
            }
            else
            {
                Console.WriteLine("Opción inválida.");
            }
        }

        /// <summary>
        /// Recorre el texto y sustituye únicamente las palabras que estén presentes en el diccionario.
        /// Conserva espacios, signos y el estilo de mayúsculas/minúsculas del término original.
        /// </summary>
        private static string TraducirParcial(string texto, Dictionary<string, string> mapa)
        {
            if (string.IsNullOrEmpty(texto)) return texto;

            var sb = new StringBuilder(texto.Length);
            var bufferPalabra = new StringBuilder();

            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];

                if (char.IsLetter(c) || char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    // Construimos token de letras (soporta acentos)
                    bufferPalabra.Append(c);
                }
                else
                {
                    // Cerramos palabra (si la hay) y la escribimos traducida
                    if (bufferPalabra.Length > 0)
                    {
                        EscribirPalabraTraducida(sb, bufferPalabra.ToString(), mapa);
                        bufferPalabra.Clear();
                    }
                    // Agregamos el separador tal cual (espacio, coma, etc.)
                    sb.Append(c);
                }
            }

            // Último token si termina en letra
            if (bufferPalabra.Length > 0)
            {
                EscribirPalabraTraducida(sb, bufferPalabra.ToString(), mapa);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Traduce una sola palabra si existe en el diccionario y adapta su capitalización.
        /// </summary>
        private static void EscribirPalabraTraducida(StringBuilder destino, string original, Dictionary<string, string> mapa)
        {
            var clave = original.ToLowerInvariant();
            if (mapa.TryGetValue(clave, out var reemplazo))
            {
                destino.Append(AjustarMayusculacion(original, reemplazo));
            }
            else
            {
                destino.Append(original);
            }
        }

        /// <summary>
        /// Replica el estilo de mayúsculas de la palabra fuente:
        /// - TODO MAYÚSCULA → salida en MAYÚSCULA
        /// - Solo inicial en mayúscula → Capitaliza la primera letra
        /// - Minúsculas → deja minúsculas
        /// </summary>
        private static string AjustarMayusculacion(string fuente, string traduccion)
        {
            if (EsMayusCompleta(fuente)) return traduccion.ToUpperInvariant();
            if (EsCapitalizada(fuente)) return CapitalizarPrimera(traduccion);
            return traduccion;
        }

        private static bool EsMayusCompleta(string s)
        {
            // Tiene al menos una letra y todas están en mayúsculas
            bool hayLetra = false, todasMayus = true;
            foreach (var ch in s)
            {
                if (char.IsLetter(ch))
                {
                    hayLetra = true;
                    if (!char.IsUpper(ch)) { todasMayus = false; break; }
                }
            }
            return hayLetra && todasMayus;
        }

        private static bool EsCapitalizada(string s)
        {
            if (s.Length == 0) return false;
            var primera = s[0];
            if (!char.IsLetter(primera)) return false;
            if (!char.IsUpper(primera)) return false;

            // El resto en minúsculas (ignorando caracteres no letra)
            for (int i = 1; i < s.Length; i++)
            {
                if (char.IsLetter(s[i]) && !char.IsLower(s[i]))
                    return false;
            }
            return true;
        }

        private static string CapitalizarPrimera(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            if (s.Length == 1) return s.ToUpperInvariant();
            return char.ToUpperInvariant(s[0]) + s.Substring(1).ToLowerInvariant();
        }
    }
}