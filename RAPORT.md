## 1\. Întrebarea

8. Ce strategie de chunking e cea mai bună?

## 2\. Rezultatele

C1: Section-Based Chunking
C2: Fixed-Size Chunking - max 300 caractere fără suprapunere
C3: Sliding Window Chunking - max 300 caractere cu suprapunere de 75 de caractere

Am salvat fișierele cu rezultatele evaluării în folderul "results" din Solution Items
(C1-sectiuni.json, C2-fixed.json, C3-overlap.json)

|  Configurația  |                                     Rezultate										  |
|       -        |                                         -                                              |
|C1 - sectiuni   |fragmente: 13; lungimea medie: 307,69; recall@1: 0,833; recall@3: 0,900; recall@5: 0,933|
|C2 - fixed      |fragmente: 19; lungimea medie: 210,53; recall@1: 0,767; recall@3: 0,867; recall@5: 0,967|
|C3 - overlap    |fragmente: 19; lungimea medie: 234,21; recall@1: 0,800; recall@3: 0,867; recall@5: 0,900|

Am rulat cele 3 strategii pe documentul regulament.md și am folosit primele 30 de întrebări din eval.json (eval_regulament.json).
Am păstrat același model de embedding (embeddinggemma) și aceeași căutare bazată pe similaritatea cosinus. Singura
variabilă modificată a fost strategia de chunking.
Metrica principală pe care am ales-o este recall@3 și am păstrat și recall@1 și recall@5 suplimentar (implementate în întâlnirea 8).

## 3\. Concluzia și implementarea

* Configurația aleasă: C1 - sectiuni

* de ce: C1 - sectiuni a obținut cel mai bun recall@3. Am ales ca metrică principală recall@3, deoarece pentru fișa 8 
am returnat trei fragmente relevante, iar pentru această metrică am obținut cel mai bun rezultat (0,900). De asemenea, 
această configurație are și cea mai mare lungime medie a fragmentelor (307,69 caractere), ceea ce înseamnă că fragmentele sunt 
mai consistente și mai ușor de înțeles. Valoarea de 90% pentru recall@3 înseamnă că, pentru 27 din 30 de întrebări, 
secțiunea relevantă a fost identificată printre primele 3 fragmente returnate. Pentru C2 și C3 diferența este de 1 întrebare
pentru recall@3 (26/30 întrebări).
C2 a obținut cel mai bun recall@5 (0,967), iar la C3 se poate observa că intrducerea suprapunerii a îmbunătățit
recall@1 (0,800 față de 0,767 la C2), dar recall@3 a rămas neschimbat.
Pentru C1 am obținut 13 fragmente (în comparație cu 19 pentru C2 și C3),numărul redus de fragmente reprezintă un avantaj
al configurației, astfel configurația aleasă obține cel mai bun rezultat pentru metrica principală.

* Unde este implementată în aplicație: Strategiile sunt implementate în Biblioteca/Rag/Chunker.cs, iar configurația 
câștigătoare este setată în Biblioteca/Rag/DocumentIndex.cs. Afișarea statisticilor este în pagina /Admin/Index și este 
implementată în AdminController.cs (și în view-ul Views/Admin/Index.cshtml). Link-ul către pagină se află în Views/Shared/_Layout.cshtml.
La evaluare am selectat opțiunea 4 din Biblioteca.Agent/Program.cs.

## 4\. Folosirea AI

* Instrumente folosite: ChatGPT
* La ce pași: soluționarea erorilor, explicații suplimentare pentru diferite concepte, sugestii de implementare și completare



