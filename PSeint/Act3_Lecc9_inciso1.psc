Algoritmo Act3_Lecc9_inciso1
	Definir num Como Entero
	Escribir "===NUMEROS IMPARES==="
	Escribir "Escriba un numero:"
	Leer num
	Para num = num Hasta 20 Con Paso 1 Hacer
		Si num mod 2 <> 0 Entonces
			Escribir num
		Fin Si
	Fin Para
FinAlgoritmo
