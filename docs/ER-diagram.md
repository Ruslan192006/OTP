# ER-диаграмма — вариант 26 «Фитнес-клуб»

```mermaid
erDiagram
    CLIENT ||--o{ SUBSCRIPTION : "оформляет"
    MEMBERSHIP_PLAN ||--o{ SUBSCRIPTION : "определяет"
    TRAINER ||--o{ GROUP_SESSION : "проводит"
    CLIENT ||--o{ ATTENDANCE : "посещает"
    GROUP_SESSION ||--o{ ATTENDANCE : "содержит"
    CLIENT { int Id PK string FullName string Phone string Email }
    TRAINER { int Id PK string FullName string Specialization string Phone }
    MEMBERSHIP_PLAN { int Id PK string Name int Duration decimal Price }
    SUBSCRIPTION { int Id PK int ClientId FK int MembershipPlanId FK date StartDate date EndDate decimal PaidAmount }
    GROUP_SESSION { int Id PK string Title int Direction int TrainerId FK datetime StartsAt int Capacity }
    ATTENDANCE { int Id PK int ClientId FK int GroupSessionId FK datetime VisitDate }
```

Сущность `Attendance` — таблица-связка для отношения многие-ко-многим между клиентами и групповыми занятиями. `MembershipDuration` — обычное перечисление сроков абонемента; `SessionOptions` — флаговое перечисление дополнительных характеристик занятия.
