# 🎲 Discrete Random Values Simulation / Моделирование дискретной случайной величины

## 📌 Overview / Обзор
**EN:**  
This project is a Windows Forms application that simulates a discrete random variable with a custom distribution.  
It compares **theoretical** and **empirical** characteristics (mean, variance) and checks statistical hypothesis using the **chi-squared test**.

**RU:**  
Этот проект представляет собой приложение на Windows Forms для моделирования дискретной случайной величины с заданным распределением.  
Программа сравнивает **теоретические** и **эмпирические** характеристики (мат. ожидание, дисперсия) и проверяет гипотезу с помощью **критерия χ²**.

---

## ⚙️ Features / Возможности
- ✍️ Manual or automatic probability input (`auto` fills remaining probability evenly)  
  Ввод вероятностей вручную или автоматический расчёт (`auto` распределяет оставшуюся вероятность поровну)  
- 📊 Comparison of theoretical vs. empirical frequencies  
  Сравнение теоретических и эмпирических частот  
- 📈 Visualization using a bar chart (empirical vs. theoretical distribution)  
  Визуализация в виде гистограммы (эмпирическое и теоретическое распределение)  
- 📐 Calculation of statistical characteristics:  
  Вычисление статистических характеристик:  
  - Mean / Мат. ожидание  
  - Variance / Дисперсия  
  - Absolute & relative errors / Абсолютные и относительные ошибки  
- ✅ Chi-squared test for hypothesis verification (α = 0.05)  
  Проверка гипотезы с помощью критерия χ² (α = 0.05)  

---

## 🖥️ Interface / Интерфейс
**EN:**  
The user enters up to **5 values** and their probabilities. After specifying the number of tests **N**, the program simulates random sampling and displays results.  

**RU:**  
Пользователь задаёт до **5 значений** и их вероятности. После указания числа испытаний **N** программа моделирует случайные выборки и отображает результаты.  

---

## 📂 File structure / Структура проекта
- `Form_Main.cs` — main logic / основная логика  
- `Validation()` — input validation / проверка ввода  
- `DrawChart()` — chart rendering / построение графика  
- `CalculateAndShowProbCharacteristics()` — calculations & output / расчёты и вывод  

---

## 📷 Screenshot / Скриншот
![Программа](images/application.png)  
*Рис. 1 — Главное окно программы*

---
