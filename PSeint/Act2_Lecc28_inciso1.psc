Algoritmo Act2_Lecc28_inciso1
	Definir cant, cont, op, suma, cantf Como Entero
	Repetir
	Escribir "===CUENTAS: RUEDA DE LA FORTUNA==="
	Escribir "Bienvenido, elija una opcion :"
	Escribir "1 - Niño"
	Escribir "2 - Adulto"
	Escribir "3 - Salir"
	Leer op
	Segun op Hacer
		1:
			Escribir Sin Saltar "Cantidad de boletos vendidos: "
			Leer cant
			cantf = 10 * cant
			suma = cant + cont
			cont = suma
			Limpiar Pantalla
			Escribir "Cantidad de boletos de niño vendidos: ",suma
			Escribir "Total de ventas: ",cantf
			Escribir "1 - Seguir  o  3 - Salir "
			Leer op
			Limpiar Pantalla
		2:
			Escribir Sin Saltar "Cantidad de boletos vendidos: "
			Leer cant
			cantf = 15 * cant
			suma = cant + cont
			cont = suma
			Limpiar Pantalla
			Escribir "Cantidad de boletos de adulto vendidos: ",suma
			Escribir "Total de ventas: ",cantf
			Escribir "1 - Seguir  o  3 - Salir "
			Leer op
			Limpiar Pantalla
		3:
			Escribir "SALIENDO DEL SISTEMA..."
		De Otro Modo:
			Escribir "Seleccione una opcion valida"
	Fin Segun
    Hasta Que op = 3
FinAlgoritmo
