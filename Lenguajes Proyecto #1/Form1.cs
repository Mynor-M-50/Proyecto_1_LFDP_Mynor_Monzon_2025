using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lenguajes_Proyecto__1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) /* Ventana */
        {

        }

        private void button1_Click(object sender, EventArgs e) /* Boton de Nuevo */
        {
            /* El texto se ha modificado */
            if (txtEditor.Modified)
            {
                DialogResult resultado = MessageBox.Show("¿Deseas guardar los cambios?", "Guardar cambios", MessageBoxButtons.YesNoCancel);
                if (resultado == DialogResult.Yes)
                {
                    /* Metodo Guardar */
                    button3_Click(sender, e);
                }
                else if (resultado == DialogResult.Cancel)
                {
                    return;
                }
            }

            /* Limpiar y cambiar titulo*/
            txtEditor.Clear();
            this.Text = "Editor - Nuevo archivo";
        }


        private void button2_Click(object sender, EventArgs e) /* Boton de Abrir*/
        {
            if (txtEditor.Modified) 
            {
                DialogResult resultado = MessageBox.Show("¿Deseas guardar los cambios?", "Guardar cambios", MessageBoxButtons.YesNoCancel);
                if (resultado == DialogResult.Yes)
                {
                    button3_Click(sender, e);
                }
                else if (resultado == DialogResult.Cancel)
                {
                    return;
                }
            }

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                txtEditor.Text = System.IO.File.ReadAllText(filePath);

                /*Cambiar el título a la ruta del archivo*/
                this.Text = "Editor - " + filePath;
            }
        }

        private void button3_Click(object sender, EventArgs e) /* Boton de Guardar */
        {
            if (string.IsNullOrEmpty(txtEditor.Text))
            {
                MessageBox.Show("No hay texto para guardar.");
                return;
            }

            /* Verificamos si ya se ha abierto un archivo previamente, 
              en cuyo caso guardamos con el mismo nombre */

            if (this.Text.Contains("Editor - "))
            {
                /* Extraer la ruta del archivo */
                string filePath = this.Text.Replace("Editor - ", ""); 
                try
                {
                    /* Guarda el contenido  de mi archivo*/
                    System.IO.File.WriteAllText(filePath, txtEditor.Text);
                    MessageBox.Show("Archivo guardado correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar el archivo: {ex.Message}");
                }
            }
            else
            {
                /* Si no se encuentra un archivo previamente abierto, 
                mostramos el cuadro de diálogo de "Guardar como"*/

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    /* Busca mi ruta de guardado */
                    string filePath = saveFileDialog.FileName;
                    try
                    {
                        /* Guardamos y actualizamos el titulo de mi edito */
                        System.IO.File.WriteAllText(filePath, txtEditor.Text); 
                        this.Text = "Editor - " + filePath; 
                        MessageBox.Show("Archivo guardado correctamente.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al guardar el archivo: {ex.Message}");
                    }
                }
            }
        }


        private void button4_Click(object sender, EventArgs e) /* Boton de Guardar Como */
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                /* Se actualiza el titulo de nuevo nombre */
                string filePath = saveFileDialog.FileName;
                System.IO.File.WriteAllText(filePath, txtEditor.Text);
                this.Text = "Editor - " + filePath; 
                MessageBox.Show("Archivo guardado correctamente.");
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e) /* Editor de Texto */
        {

        }

        private void Errores_TextChanged(object sender, EventArgs e) /* Caja De Errores */
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) /* Tabla de Errores */
        {

        }

        private void BuscadorTexto_TextChanged(object sender, EventArgs e) /* Busqueda de Patrones */
        {

        }

        private void button6_Click(object sender, EventArgs e) /* Boton de Busqueda de Patrones */
        {
            /* Cadena que debe de buscar */
            string patron = txtBuscar.Text; 
            if (string.IsNullOrEmpty(patron))
            {
                MessageBox.Show("Por favor, ingresa un patrón de búsqueda.");
                return;
            }

            /* Limpiar cualquier cosa resaltada */
            txtEditor.SelectAll();
            txtEditor.SelectionBackColor = Color.White;

            int coincidencias = 0;
            int index = 0;

            while ((index = txtEditor.Text.IndexOf(patron, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                /* Resalta mis coincidencias */
                txtEditor.Select(index, patron.Length);
                txtEditor.SelectionBackColor = Color.Yellow;

                /* Cuenta y mueve mi indice para buscar las coincidencias */
                coincidencias++;
                index = index + patron.Length;  
            }

            /* Numero total encontado de coincidencias */
            MessageBox.Show($"Cadena buscada: '{patron}'\nNo. Repeticiones: {coincidencias} veces");
        }

        private void button5_Click_1(object sender, EventArgs e) /* Boton de Analizar */
        {
            txtErrores.Clear();
            tablaTokens.Rows.Clear();

            string[] lineas = txtEditor.Lines;
            int lineaActual = 1;

            bool dentroDeComentarioBloque = false;
            string comentarioEnBloque = "";
            int lineaInicioComentarioBloque = 0;

            foreach (string linea in lineas)
            {
                int columna = 1;
                string lineaActualTexto = linea;

                /* Comentario con bloque multilinea */
                if (dentroDeComentarioBloque)
                {
                    comentarioEnBloque = comentarioEnBloque + linea + "\n";

                    if (linea.Contains("*/"))
                    {
                        dentroDeComentarioBloque = false;
                        tablaTokens.Rows.Add("Comentario en bloque", comentarioEnBloque.Trim(), lineaInicioComentarioBloque, columna);
                        comentarioEnBloque = "";
                    }

                    lineaActual++;
                    continue;
                }

                /* Comentario de una sola linea */
                if (EsComentarioLinea(linea))
                {
                    int idx = linea.IndexOf("#");
                    tablaTokens.Rows.Add("Comentario de una sola línea", linea.Substring(idx), lineaActual, columna);
                    lineaActual++;
                    continue;
                }

                /* Inicio de comentario en bloque */
                if (linea.Contains("/*"))
                {
                    int idxInicio = linea.IndexOf("/*");
                    int idxFin = linea.IndexOf("*/", idxInicio);

                    if (idxFin != -1)
                    {
                        string comentario = linea.Substring(idxInicio, idxFin - idxInicio + 2);
                        tablaTokens.Rows.Add("Comentario en bloque", comentario.Trim(), lineaActual, columna);

                        /* Seguir analizando lo que esta antes y despues del comentario */
                        lineaActualTexto = linea.Substring(0, idxInicio) + " " + linea.Substring(idxFin + 2);
                    }
                    else
                    {
                        /* Error si no se cierra en la misma linea */
                        txtErrores.AppendText($"Error en línea {lineaActual}, columna {columna}: comentario en bloque no cerrado en la misma línea.\r\n");

                        /* Elimino el comentario de esa linea para que pueda evaluar el anterior */
                        lineaActualTexto = linea.Substring(0, idxInicio);
                    }
                }



                /* Analizador para mis Tokens normales */
                string palabra = "";
                bool dentroDeLiteral = false;
                char tipoComilla = '\0';

                for (int i = 0; i < lineaActualTexto.Length; i++)
                {
                    char c = lineaActualTexto[i];

                    /* Iniciar un literal */
                    if (!dentroDeLiteral && (c == '"' || c == '\''))
                    {
                        dentroDeLiteral = true;
                        tipoComilla = c;
                        palabra = palabra + c;
                        continue;
                    }

                    /* Dentro del literal */
                    if (dentroDeLiteral)
                    {
                        palabra = palabra + c;
                        if (c == tipoComilla)
                        {
                            dentroDeLiteral = false;
                            ProcesarPalabra(palabra, lineaActual, columna);
                            palabra = "";
                        }
                        continue;
                    }
                    /* Tokns simples como ( ) ; = etc */
                    if (EsTokenSimple(c.ToString()))
                    {
                        if (palabra != "")
                        {
                            ProcesarPalabra(palabra, lineaActual, columna);
                            palabra = "";
                        }
                        /*  Verificar tokens dobles como <=, >=, ==, etc. */
                        if (i + 1 < lineaActualTexto.Length)
                        {
                            string doble = c.ToString() + lineaActualTexto[i + 1].ToString();
                            if (EsTokenDoble(doble))
                            {
                                ProcesarPalabra(doble, lineaActual, columna);
                                i++; /* Saltar el segundo carácter */
                                continue;
                            }
                        }

                        /* Procesa mi caracter simple */
                        ProcesarPalabra(c.ToString(), lineaActual, columna);
                    }
                    else if (EsCaracterEspecial(c))
                    {
                        if (palabra.Length > 0)
                        {
                            ProcesarPalabra(palabra, lineaActual, columna);
                            palabra = "";
                        }
                    }
                    else
                    {
                        palabra = palabra + c;
                    }
                }

                /* Ultima palabra, si queda */
                if (palabra.Length > 0 && !dentroDeLiteral)
                {
                    ProcesarPalabra(palabra, lineaActual, columna);
                }
                else if (dentroDeLiteral)
                {
                    txtErrores.AppendText($"Error en línea {lineaActual}, columna {columna}: Literal no cerrado: {palabra}\r\n");
                }

                lineaActual++;
            }

            /* Comentario en Bloque suin cerrar */
            if (dentroDeComentarioBloque)
            {
                txtErrores.AppendText($"Error: comentario en bloque iniciado en línea {lineaInicioComentarioBloque} no fue cerrado.\r\n");
            }
        }

        private void ProcesarPalabra(string palabra, int lineaActual, int columna)
        {
            /* Revisa si es una palabra reservada */
            if (EsPalabraReservada(palabra))
            {
                tablaTokens.Rows.Add("Palabra reservada", palabra, lineaActual, columna);
                Console.WriteLine($"Palabra reservada válida: {palabra}");
            }

            /* Revisa un numero entero valido*/
            else if (EsEntero(palabra))
            {
                tablaTokens.Rows.Add("Número entero", palabra, lineaActual, columna);
                Console.WriteLine($"Número entero válido: {palabra}");
            }

            /* Revisa un numero decimal valido  */
            else if (EsDecimal(palabra))
            {
                tablaTokens.Rows.Add("Número decimal", palabra, lineaActual, columna);
                Console.WriteLine($"Número decimal válido: {palabra}");
            }

            /* Revisa un identificador valido */
            else if (EsIdentificador(palabra))
            {
                tablaTokens.Rows.Add("Identificador", palabra, lineaActual, columna);
                Console.WriteLine($"Identificador válido: {palabra}");
            }

            /* Revisa un literal valido */
            else if (EsLiteral(palabra))
            {
                tablaTokens.Rows.Add("Literal", palabra, lineaActual, columna);
                Console.WriteLine($"Literal válido: {palabra}");
            }

            /* Revisa Signos de puntuacion validos */
            else if (EsSignoDePuntuacion(palabra))
            {
                tablaTokens.Rows.Add("Signo de puntuación", palabra, lineaActual, columna);
                Console.WriteLine($"Signo de puntuación válido: {palabra}");
            }

            /* Revisa un operador aritmetico valido */
            else if (EsOperadorAritmetico(palabra))
            {
                tablaTokens.Rows.Add("Operador aritmético", palabra, lineaActual, columna);
                Console.WriteLine($"Operador aritmético válido: {palabra}");
            }

            /* Revisa un operador racional valido */
            else if (EsOperadorRelacional(palabra))
            {
                tablaTokens.Rows.Add("Operador relacional", palabra, lineaActual, columna);
                Console.WriteLine($"Operador relacional válido: {palabra}");
            }

            /* Revisa un operador logico valido */
            else if (EsOperadorLogico(palabra))
            {
                tablaTokens.Rows.Add("Operador lógico", palabra, lineaActual, columna);
                Console.WriteLine($"Operador lógico válido: {palabra}");
            }

            /* REvisa operador de asignacion valido */
            else if (EsOperadorAsignacion(palabra))
            {
                tablaTokens.Rows.Add("Operador de asignación", palabra, lineaActual, columna);
                Console.WriteLine($"Operador de asignación válido: {palabra}");
            }

            /* Revisa signo de agrupacion valido */
            else if (EsSignoDeAgrupacion(palabra))
            {
                tablaTokens.Rows.Add("Signo de agrupación", palabra, lineaActual, columna);
                Console.WriteLine($"Signo de agrupación válido: {palabra}");
            }

            else
            {
                /* Si la palabra no es valida, mostrara un error */
                txtErrores.AppendText($"Error en línea {lineaActual}, columna {columna}: '{palabra}' no es válido.\r\n");
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }


        /* Opcion de contentMenuStrip (Copiar) */
        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Copy();
        }

        /* Opcion de contentMenuStrip (Pegar) */
        private void pegarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            txtEditor.Paste();
        }

        /* Opcion de contentMenuStrip (Cortar) */
        private void cortarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            txtEditor.Cut();
        }

        /* Opcion de contentMenuStrip (Deshacer) */
        private void deshacerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (txtEditor.CanUndo)
                txtEditor.Undo();
        }

        /* Opcion de contentMenuStrip (Rehacer) */
        private void rehacerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (txtEditor.CanRedo)
                txtEditor.Redo();
        }

        /* Metodo si es Entero */
        public bool EsEntero(string lexema)
        {
            int estado = 0;  // Empezamos en mi estado q0

            for (int i = 0; i < lexema.Length; i++)
            {
                char c = lexema[i];

                switch (estado)
                {
                    case 0: // Estado q0 inicio

                    /* Si encuentra + o -, pasa al estado q1 
                    Si es un número distinto de 0, pasa al estado q2
                    Si es solo "0", es válido
                    Cualquier otro caso no es válido */

                    if (c == '+' || c == '-') estado = 1;
                    else if (char.IsDigit(c) && c != '0') estado = 2; 
                    else if (c == '0' && lexema.Length == 1) return true;
                    else return false;
                    break;

                    /* Estado q1: después de encontrar un signo
                    Si encuentra un número distinto de 0, va al estado q2
                    Si no es un dígito, no es válido */

                    case 1:
                        if (char.IsDigit(c) && c != '0') estado = 2;
                        else return false; 
                        break;

                    /* Estado q2: validando números enteros
                    Continúa aceptando dígitos
                    Si encuentra algo que no es un dígito, es inválido */

                    case 2:
                        if (char.IsDigit(c)) estado = 2; 
                        else return false;
                        break;
                }
            }

            /* Si termina en estado q2, es un número entero válido */
            return estado == 2; 
        }

        /* Método si es Decimal */
        public bool EsDecimal(string lexema)
        {
            /* Empezamos en el estado q0 nicio */

            int estado = 0;

            for (int i = 0; i < lexema.Length; i++)
            {
                char c = lexema[i];

                switch (estado)
                {
                    /* Estado q0: inicio
                    Si encuentra + o -, pasa al estado q1
                    Si es un dígito, pasa al estado q2
                    Si no es ninguno de estos, no es válido */

                    case 0:
                        if (c == '+' || c == '-') estado = 1;
                        else if (c >= '0' && c <= '9') estado = 2;
                        else return false;
                        break;

                    /* Estado q1: Después de un signo
                    Si encuentra un dígito, pasa al estado q2
                    Si no es un dígito, no es válido */

                    case 1:
                        if (c >= '0' && c <= '9') estado = 2;
                        else return false;
                        break;

                    /*Estado q2: Validando la parte entera del número
                    Si encuentra un dígito, sigue en el estado q2
                    Si encuentra un punto, pasa al estado q3
                    Si no es ninguno de estos, no es válido */

                    case 2:
                        if (c >= '0' && c <= '9') estado = 2;
                        else if (c == '.') estado = 3;
                        else return false;
                        break;

                    /* Estado q3: Después de un punto
                    Si encuentra un dígito, pasa al estado q4
                    Si no es un dígito, no es válido */

                    case 3:
                        if (c >= '0' && c <= '9') estado = 4;
                        else return false;
                        break;

                    /* Estado q4: Validando la parte decimal del número
                    Si encuentra un dígito, sigue en el estado q4
                    Si no es un dígito, no es válido */

                    case 4:
                        if (c >= '0' && c <= '9') estado = 4;
                        else return false;
                        break;
                }
            }

            /* Si termina en estado q4, es un número decimal válido */

            return estado == 4;
        }


        /* Método si es un Identificador */
        public bool EsIdentificador(string lexema)
        {
            /* Empezamos en el estado q0 */
            int estado = 0;

            for (int i = 0; i < lexema.Length; i++)
            {
                char c = lexema[i];

                switch (estado)
                {
                    /* Empezamos en el estado q0
                    Estado q0: inicio, esperando un signo $ 
                    Si encuentra $, va al estado q1
                    Si no es $, no es un identificador válido */

                    case 0:
                        if (c == '$') estado = 1;
                        else return false; 
                        break;

                    /* Estado q1: después del $, debe haber letras, dígitos, _ o - */

                    case 1:
                         if (char.IsLetter(c) || char.IsDigit(c) || c == '-' || c == '_') estado = 2; // Si encuentra una letra, número, _ o -, va al estado q2
                         else return false; // Cualquier otro carácter no es válido
                        break;

                    /* Estado 2: después de una letra, número, _ o -, puede seguir encontrando letras, números, _ o - 
                    Continúa aceptando letras, dígitos, _ o -
                    Si encuentra algo que no es válido, termina el análisis */

                    case 2:
                        if (char.IsLetter(c) || char.IsDigit(c) || c == '-' || c == '_') estado = 2;
                        else return false; 
                         break;
                    }
                }

            /* Si termina en estado q2, es un identificador valido */
            return estado == 2; 
        }

        private List<string> palabrasReservadas = new List<string>
        {
            "if", "class", "for", "then", "else", "public", "private", "package", "import",
            "static", "void", "int", "true", "false", "extends", "short", "boolean", "float",
            "interface", "final", "protected", "return", "while", "case", "implements"
        };

        /* Método para ver si es una palabra reservada */
        public bool EsPalabraReservada(string palabra)
        {
            /* En este caso no es un autómata, solo verificamos si la palabra está en la lista de palabras reservadas
            Retorna verdadero si es una palabra reservada */

            return palabrasReservadas.Contains(palabra); 
        }



        /* Método si es un Literall */
        public bool EsLiteral(string lexema)
        {
            if (lexema.Length < 2) return false;

            char inicio = lexema[0];
            char fin = lexema[lexema.Length - 1];

            /* Solo acepta si inicia y trmina con la misma comilla */
            if ((inicio == '"' && fin == '"') || (inicio == '\'' && fin == '\''))
            {
                for (int i = 1; i < lexema.Length - 1; i++)
                {
                    char c = lexema[i];

                    if (c == inicio || c == '\n' || c == '\r' || c == '\t')
                    {
                        /* No se aceptan comillas interns ni saltos de línea */

                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        /* Método si es un signo de puntuacion */
        public bool EsSignoDePuntuacion(string lexema)
        {
            /* Comprobamos si el lexea es uno de los signos de puntuaión válidos */
            return lexema == "." || lexema == "," || lexema == ";" || lexema == ":";
        }

        /* Método si es un Operador Aritmetico */
        public bool EsOperadorAritmetico(string lexema)
        {
            /* Comprobamos si el lexema es uno de los operadres aritméticos válidos */
            return lexema == "^" || lexema == "*" || lexema == "/" || lexema == "+" || lexema == "-";
        }

        /* Método si es un operador Racional */
        public bool EsOperadorRelacional(string lexema)
        {
            /* Comprobams si el lexema es uno de los operadores relacionales válidos */
            return lexema == "<" || lexema == ">" || lexema == "<=" || lexema == ">=";
        }

        /* Método si es un Operador Logico */
        public bool EsOperadorLogico(string lexema)
        {
            /* Comprobamos si el lexema es uno de los operadores lógicos válidos */
            return lexema == "&&" || lexema == "||";
        }

        /* Método si es un Operador de Asignacion */
        public bool EsOperadorAsignacion(string lexema)
        {
            /* Comprobamos si el lexem es el operador de asignación "=" */

            return lexema == "=";
        }

        /* Método si es un Signo de Agrupacion */
        public bool EsSignoDeAgrupacion(string lexema)
        {
            /* Comprobamos si el lexema es uno de los signos de agrupación válidos */

            return lexema == "(" || lexema == ")" || lexema == "[" || lexema == "]" || lexema == "{" || lexema == "}";
        }

        /* Método si es un Comentario en Linea */
        public bool EsComentarioLinea(string lexema)
        {
            if (lexema.Length > 0 && lexema[0] == '#')
            {
                /* Comentario de una sola línea */
                return true; 
            }
            return false;
        }

        /* Método si es Un comentario en Bloque */
        public bool EsComentarioEnBloque(string lexema, ref bool errorComentario)
        {
            // Verificamos que el comentario comienza con "/*" y termina con "*/
            
            if (lexema.Length >= 4 && lexema.Substring(0, 2) == "/*")
            {
                int comentarioLength = lexema.Length;

                /* Verificar si el comentario termina correctamente */
                if (lexema.Substring(comentarioLength - 2, 2) == "*/")
                {
                    /* Comentario en bloque correctamente cerrado */
                    return true; 
                }
                else
                {
                    /*Si no encuentra el cierre del comentario, marcar el error */
                    errorComentario = true;
                    return false;
                }
            }
            return false;
        }

        /* Método si es Un Caracter Especial */
        public bool EsCaracterEspecial(char c)
        {
            // Verificar si el carácter es un espacio, salto de línea, tabulador, retorno de carro o salto de página
            return c == ' ' || c == '\n' || c == '\t' || c == '\r' || c == '\f';
        }

        /* Método para verficar si un lexema es un token simple */
        public bool EsTokenSimple(string lexema)
        {
            /* Verificar si el lexema es uno de los siguientes tokens simples */

            return lexema == "(" || lexema == ")" || lexema == "{" || lexema == "}" ||
                   lexema == "[" || lexema == "]" || lexema == ";" || lexema == ":" ||
                   lexema == "," || lexema == "+" || lexema == "-" || lexema == "*" ||
                   lexema == "/" || lexema == "=" || lexema == "<" || lexema == ">";
        }

        /* Método para verificar si un lexema es un token doble */
        public bool EsTokenDoble(string lexema)
        {
            /* Verificar si el lexema es uno de los siguientes tokens dobles */

            return lexema == ">=" || lexema == "<=" || lexema == "==" || lexema == "!=" ||
                   lexema == "&&" || lexema == "||";
        }

    }
}
