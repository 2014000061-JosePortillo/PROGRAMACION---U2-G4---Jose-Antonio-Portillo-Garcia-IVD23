Algoritmo Act3_Lecc15_inciso1
	Definir num, suma, mult, cant Como Entero
	Escribir "===NUMEROS PRIMOS ENTRE EL 1 AL 100==="
	suma = 0
	cant = 0
	Para num=1 Hasta 20 Hacer
		mult= num*7
		Escribir "Múltiplo ", num, ": ", mult
		suma = suma + mult
		Si mult mod 2 = 0 Entonces
			cant= cant + 1
		Fin Si
	Fin Para
	Escribir "Hay ",cant, " numeros pares en total"
	Escribir "La suma total de los multiplos de 7 es: ", suma
FinAlgoritmo
