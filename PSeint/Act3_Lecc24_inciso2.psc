Algoritmo Act3_Lecc24_inciso2
	Definir num, suma, div, i Como Entero
	Escribir "===SUMA DE NUMEROS ENTEROS==="
	Leer num
	suma = 0
	cant = 0
	Para num=num Hasta 1 Con Paso -1 Hacer
		div = 0
		Para i = 1 Hasta num Hacer
			div = div + 1 
		Fin Para
		suma = suma + num
		Escribir num
	Fin Para
	Escribir "La suma total de los numeros es: ", suma
FinAlgoritmo
