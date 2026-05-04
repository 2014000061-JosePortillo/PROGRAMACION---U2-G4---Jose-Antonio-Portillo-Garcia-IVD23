Algoritmo Act1_Lecc11_inciso1
	Definir num Como Entero
	Repetir
		Escribir "===ESPACIOS DEL ESTACIONAMIENTO==="
		Escribir Sin Saltar "Numero de Espacios ocupados:"
		Leer num
		Si num < 200 Entonces
			Escribir "Quedan ", 200 - num, " espacios libres"
		Esperar Tecla
		Limpiar Pantalla
		SiNo
			Escribir "Ya no hay espacios libres"
		Fin Si
	Hasta Que num == 200
FinAlgoritmo
