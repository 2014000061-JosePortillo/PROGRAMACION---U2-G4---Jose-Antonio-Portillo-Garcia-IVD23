Algoritmo Act1_Lecc15_inciso1
	Definir cant, cont, op, suma Como Entero
	Escribir "===CUENTAS: RUEDA DE LA FORTUNA==="
	Escribir "Bienvenido, elija una opcion:"
	Escribir "1 - Cuenta de ventas"
	Escribir "2 - Salir"
	Leer op
	Mientras op <> 2 Hacer
		Segun op Hacer
			1:
				Escribir Sin Saltar "Cantidad de dinero en ventas obtenida: "
				Leer cant
				suma = cant + cont
				cont = suma
				Escribir "Total de ventas: ",suma
				Escribir "1 - Seguir o 2 - Salir "
				Leer op
				Limpiar Pantalla
			2:
				Escribir "Saliendo del sistema..."
			De Otro Modo:
				Escribir "Seleccione opcion valida"
		Fin Segun
	Fin Mientras
FinAlgoritmo
