Console.WriteLine("EVALUACION DE PRESTAMO BANCARIO");
Console.WriteLine("Tipo de solicitante \n1 Empleado fijo \n2 Temporal \n3 Independiente \n4 Estudiante");
int tipo = int.Parse(Console.ReadLine());
Console.WriteLine("Ingreso mensual");
double ingreso = double.Parse(Console.ReadLine());
Console.WriteLine("Antiguedad laboral en meses");
int antiguedad = int.Parse(Console.ReadLine());
Console.WriteLine("Monto solicitado");
double monto = double.Parse(Console.ReadLine());
Console.WriteLine("Historial crediticio \n1 Excelente \n2 Bueno \n3 Regular \n4 Malo");
int historial = int.Parse(Console.ReadLine());
Console.WriteLine("Tiene fiador S/N");
string fiador = Console.ReadLine();
string resultado = "";
string motivo = "";
if (tipo >= 1 && tipo <= 4 && historial >= 1 && historial <= 4 && ingreso > 0 && monto > 0 && antiguedad >= 0 && (fiador == "s" || fiador == "n"))
{
    switch (historial)
    {
        case 4:
            if (fiador == "s" && monto <= 5000)
            {
                resultado = "Aprobado con condiciones";
                motivo = "Historial malo pero tiene fiador y monto pequeno";
            }
            else
            {
                resultado = "Rechazado";
                motivo = "Historial crediticio malo";
            }
            break;

        case 3:
            if (monto > ingreso * 0.6)
            {
                resultado = "Rechazado";
                motivo = "Monto alto para historial regular";
            }
            break;
    }
    if (resultado == "")
    {
        switch (tipo)
        {
            case 1:
                if (antiguedad >= 6 && ingreso >= monto * 0.3)
                {
                    resultado = "Aprobado";
                    motivo = "Empleado fijo estable";
                }
                else
                {
                    resultado = "Aprobado con condiciones";
                    motivo = "Falta estabilidad o ingreso justo";
                }
                break;

            case 2:
                if (antiguedad >= 12 && ingreso >= monto * 0.4)
                {
                    resultado = "Aprobado";
                    motivo = "Temporal con buena estabilidad";
                }
                else
                {
                    resultado = "Rechazado";
                    motivo = "Temporal con poca estabilidad";
                }
                break;

            case 3:
                if (ingreso >= monto * 0.5)
                {
                    resultado = "Aprobado";
                    motivo = "Independiente con ingreso suficiente";
                }
                else
                {
                    resultado = "Rechazado";
                    motivo = "Independiente necesita mayor ingreso";
                }
                break;

            case 4:
                if (fiador == "s")
                {
                    resultado = "Aprobado con condiciones";
                    motivo = "Estudiante con fiador";
                }
                else
                {
                    resultado = "Rechazado";
                    motivo = "Estudiante necesita fiador";
                }
                break;

            default:
                Console.WriteLine("Opcion no valida");
                break;
        }
    }

    Console.WriteLine("Resultado: " + resultado);
    Console.WriteLine("Motivo: " + motivo);
}
else
{
    Console.WriteLine("Datos ingresados no validos");
}