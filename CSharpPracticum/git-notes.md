# Git-практика — результаты выполнения

## Общая история
- Ветка `main` содержит все 50 заданий.
- Созданы ветки `level-1`, `level-2`, `level-3`.
- На каждое задание создан отдельный Conventional Commit.
- Созданы ветки `feature/git-basics` (3 коммита) и `conflict-branch` для демонстрации реального конфликта в README.

## Задание 15 — базовые операции
Созданы коммиты по заданиям 1–15; ветка `level-1` указывает на завершение первого уровня. Для демонстрации конфликта и слияния в истории также сохранены отдельные feature-ветки и merge-практика.

## Задание 35 — .gitignore, .editorconfig, PR и rebase
- Отдельный коммит конфигурации: `chore: add gitignore and editorconfig`.
- Ветка `feature/task-35`: три Conventional Commits.
- Выполнен локальный squash merge ветки в `main` как локальный аналог слияния PR.
- Файл `PR_TASK_35.md` содержит описание PR и проверки. **Удалённый Pull Request не создан**: для него нужен URL GitHub/GitLab-репозитория и авторизация пользователя.
- Ветка `feature/rebase-demo` создана, 3 коммита объединены через `git rebase -i HEAD~3`.

До rebase:
```text
7e82a19 docs(rebase): add third demo step
eb33d71 docs(rebase): add second demo step
f230fb5 docs(rebase): add first demo step
```
После rebase:
```text
d83e097 docs(rebase): combine demo steps
126fc01 feat(git): complete task 35 workflow
e8c6654 chore: add gitignore and editorconfig
```

## Задание 46 — stash / stash pop
До переключения ветки `git stash list`:
```text
stash@{0}: On main: task-46-stash-demo
```
Изменения восстановлены командой `git stash pop`. После восстановления список stash: `(пусто)`.

## Задание 47 — squash четырёх коммитов
До rebase:
```text
3dbab55 docs(squash): add step 4
7e96219 docs(squash): add step 3
3504339 docs(squash): add step 2
e5cb1f5 docs(squash): add step one
```
После `git rebase -i HEAD~4`:
```text
e8b991c docs(squash): combine four demo commits
9a8f0b3 test(library): add five library unit tests
d2c1560 feat(level-3): add task 45
```
Ветка `feature/squash-demo` содержит один объединённый коммит поверх базовой истории.

## Задание 48 — тег v1.0.0
Создан аннотированный локальный тег `v1.0.0` на стабильном коммите. `git show v1.0.0`:
```text
tag v1.0.0
Tagger:     CSharp Practicum <practicum@example.local>
TaggerDate: Tue Dec 15 17:57:42 2026 +0000

Release v1.0.0

commit d8e40d5768a5c166df301841e6c6b88af335df49
Author:     CSharp Practicum <practicum@example.local>
AuthorDate: Tue Dec 15 17:57:42 2026 +0000
Commit:     CSharp Practicum <practicum@example.local>
CommitDate: Tue Dec 15 17:57:42 2026 +0000

    feat(level-3): add task 48
```
Тег не отправлен на сервер, так как удалённый `origin` не настроен. После подключения репозитория: `git push origin v1.0.0`.

## Задание 49 — reflog
Создан коммит `b026053693aea64580da23e5cda8580814814a85`, затем выполнен `git reset --hard HEAD~1`, после чего коммит восстановлен командой `git reset --hard b026053693aea64580da23e5cda8580814814a85`.

`git reflog` после удаления:
```text
d8e40d5 HEAD@{0}: reset: moving to HEAD~1
b026053 HEAD@{1}: commit: chore(reflog): create recoverable commit
d8e40d5 HEAD@{2}: commit: feat(level-3): add task 48
e7dafea HEAD@{3}: commit: feat(level-3): add task 47
697d81c HEAD@{4}: commit: feat(level-3): add task 46
```
`git reflog` после восстановления:
```text
b026053 HEAD@{0}: reset: moving to b026053693aea64580da23e5cda8580814814a85
d8e40d5 HEAD@{1}: reset: moving to HEAD~1
b026053 HEAD@{2}: commit: chore(reflog): create recoverable commit
d8e40d5 HEAD@{3}: commit: feat(level-3): add task 48
e7dafea HEAD@{4}: commit: feat(level-3): add task 47
```

## Задание 50 — bisect
Создана история из 12 последовательных шагов; в шаге 6 внесено намеренно ошибочное значение. `git bisect start`, `git bisect bad`, `git bisect good aee0b75061535d84cdd7e9e3161e03a6b1693c74` и `git bisect run` нашли ошибочный коммит.

Результат `git bisect run`:
```text
running '/mnt/data/check_bisect.sh'
Bisecting: 2 revisions left to test after this (roughly 2 steps)
[bbed75b8bfacdeb66cc11c4f4119ef68e1b2433e] chore(bisect): history step 03
running '/mnt/data/check_bisect.sh'
Bisecting: 0 revisions left to test after this (roughly 1 step)
[99367080a05d109b46ef7cf85ba38b6ead5f2823] chore(bisect): history step 05
running '/mnt/data/check_bisect.sh'
654383d9a1c8c5b81f8c0b8a7dd3fc7287b2266f is the first bad commit
commit 654383d9a1c8c5b81f8c0b8a7dd3fc7287b2266f
Author: CSharp Practicum <practicum@example.local>
Date:   Tue Dec 15 17:57:42 2026 +0000

    chore(bisect): history step 06

 bisect-step-06.txt | 1 +
 bisect-value.txt   | 2 +-
 2 files changed, 2 insertions(+), 1 deletion(-)
 create mode 100644 bisect-step-06.txt
bisect found first bad commit
```
Журнал bisect:
```text
git bisect start
# status: waiting for both good and bad commits
# bad: [442b37ab12067d062c26504d833e6323807ceae1] chore(bisect): history step 12
git bisect bad 442b37ab12067d062c26504d833e6323807ceae1
# status: waiting for good commit(s), bad commit known
# good: [aee0b75061535d84cdd7e9e3161e03a6b1693c74] test(bisect): add known-good baseline
git bisect good aee0b75061535d84cdd7e9e3161e03a6b1693c74
# bad: [654383d9a1c8c5b81f8c0b8a7dd3fc7287b2266f] chore(bisect): history step 06
git bisect bad 654383d9a1c8c5b81f8c0b8a7dd3fc7287b2266f
# good: [bbed75b8bfacdeb66cc11c4f4119ef68e1b2433e] chore(bisect): history step 03
git bisect good bbed75b8bfacdeb66cc11c4f4119ef68e1b2433e
# good: [99367080a05d109b46ef7cf85ba38b6ead5f2823] chore(bisect): history step 05
git bisect good 99367080a05d109b46ef7cf85ba38b6ead5f2823
# first bad commit: [654383d9a1c8c5b81f8c0b8a7dd3fc7287b2266f] chore(bisect): history step 06
```
После поиска выполнен `git bisect reset`.

## Публикация на GitHub/GitLab
Локальные ветки и тег подготовлены. Чтобы опубликовать их и создать настоящий PR, добавьте свой remote:
```bash
git remote add origin <URL-вашего-репозитория>
git push -u origin main
git push origin level-1 level-2 level-3 feature/task-35
git push origin v1.0.0
```
Затем создайте PR `feature/task-35` → `main` в интерфейсе GitHub/GitLab. В этом архиве удалённая публикация не выполнялась.


## Задание 15 — конфликт и merge (реально выполнено)
- Создана `feature/git-basics` от ветки `level-1`, созданы три коммита и выполнено merge в `main`.
- Создана `conflict-branch`; в ней и в `main` изменена одна и та же строка заголовка README.
- `git merge conflict-branch` вызвал конфликт; файл README разрешён вручную, создан merge-коммит.

Вывод `git log --graph --oneline --all` (последние 30 коммитов):
```text
* ad85ccb (HEAD -> main) docs: clarify implementation notes
* 26855c0 docs(git): note three-commit task 15 branch
*   8da9ec2 merge: finish three-commit git basics branch
|\  
| * 0a92c06 (feature/git-basics) docs(git): add third feature step
| * f315266 docs(git): add second feature step
* | d296938 fix: complete task implementations and menu navigation
* | ee89d11 docs(git): record task 15 conflict resolution
* |   54c9b62 merge: resolve README conflict
|\ \  
| * | 158af39 (conflict-branch) docs(git): change README heading in conflict branch
* | | ec3bf9d docs(git): change README heading in main
|/ /  
* | cb1f90d merge: integrate git basics feature
|\| 
| * cbd3728 docs(git): demonstrate feature branch
* | 82a64af chore: clean temporary git exercise files
* | c931e1a docs: finalize practicum documentation
* | 59ae6bb docs(git): record completed git exercises
* | 3798bf4 (level-3) feat(level-3): add task 50
* | 442b37a chore(bisect): history step 12
* | 2ff0bf2 chore(bisect): history step 11
* | b82d72e chore(bisect): history step 10
* | 2dc151e chore(bisect): history step 09
* | 048e681 chore(bisect): history step 08
* | 50c5147 chore(bisect): history step 07
* | 654383d chore(bisect): history step 06
* | 9936708 chore(bisect): history step 05
* | 241a3d4 chore(bisect): history step 04
* | bbed75b chore(bisect): history step 03
* | c9dd424 chore(bisect): history step 02
* | 0e486e7 chore(bisect): history step 01
* | aee0b75 test(bisect): add known-good baseline
* | 4744f6d feat(level-3): add task 49
```


## Проверка истории ветки feature/git-basics
```text
0a92c06 docs(git): add third feature step
f315266 docs(git): add second feature step
cbd3728 docs(git): demonstrate feature branch
55299d5 feat(level-1): add task 15
```
