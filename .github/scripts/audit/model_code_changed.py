#!/usr/bin/env python3
"""Whether a model's code changed between two commits (concept 24, "Kosten der CI", option 8, A1056).

A model says something new only when what it computes changed: its own code or the code of a local module it imports
(bst_assign_model imports bst_horn_model, tank_pull_defense_model imports party_ttk_model). Code is the Python syntax
tree without comments and without docstrings; every other string counts, since a model prints and compares them. A
comment or docstring rewrite leaves the tree as it was and runs nothing; a model that is new at the second commit runs.

    python3 .github/scripts/audit/model_code_changed.py <base> <head> <model>   # exit 0: changed, run it; 1: unchanged
    python3 .github/scripts/audit/model_code_changed.py --self-test
"""
import ast
import subprocess
import sys

AUDIT = '.github/scripts/audit'


def code_of(source):
    """The syntax tree of source as text, without docstrings; None when it does not parse (counts as changed)."""
    try:
        tree = ast.parse(source)
    except SyntaxError:
        return None
    for node in ast.walk(tree):
        if isinstance(node, (ast.Module, ast.ClassDef, ast.FunctionDef, ast.AsyncFunctionDef)):
            body = node.body
            if body and isinstance(body[0], ast.Expr) and isinstance(body[0].value, ast.Constant) \
                    and isinstance(body[0].value.value, str):
                node.body = body[1:] or [ast.Pass()]
    return ast.dump(tree, include_attributes=False)


def local_imports(source, exists):
    """The names of the modules source imports that exist beside it (exists(name) -> bool)."""
    try:
        tree = ast.parse(source)
    except SyntaxError:
        return set()
    names = set()
    for node in ast.walk(tree):
        if isinstance(node, ast.Import):
            names.update(alias.name.split('.')[0] for alias in node.names)
        elif isinstance(node, ast.ImportFrom) and node.module and node.level == 0:
            names.add(node.module.split('.')[0])
    return {name for name in names if exists(name)}


def changed(read, base, head, model):
    """Whether model or a local module it imports, at any depth, has other code at head than at base.

    read(rev, name) gives the source of module name at rev, or None where it does not exist."""
    seen = set()
    todo = [model]
    while todo:
        name = todo.pop()
        if name in seen:
            continue
        seen.add(name)
        new = read(head, name)
        old = read(base, name)
        if new is None:
            # Gone at head: an import of it fails there, and the model's own run shows that.
            continue
        if old is None:
            return True
        new_code = code_of(new)
        if new_code is None or new_code != code_of(old):
            return True
        todo.extend(local_imports(new, lambda m, rev=head: read(rev, m) is not None))
    return False


def git_read(rev, name):
    result = subprocess.run(['git', 'show', f'{rev}:{AUDIT}/{name}.py'], capture_output=True, text=True)
    return result.stdout if result.returncode == 0 else None


def self_test():
    model = '"""Model of X."""\nimport helper\n\ndef run():\n    """Runs it."""\n    return helper.f(2)  # two\n'
    helper = 'def f(x):\n    return x + 1\n'
    base = {'m': model, 'helper': helper}

    def check(head, expected, why):
        revs = {'base': base, 'head': head}
        got = changed(lambda rev, name: revs[rev].get(name), 'base', 'head', 'm')
        assert got == expected, f'{why}: changed={got}, expected {expected}'

    check(dict(base), False, 'same text')
    check({**base, 'm': model.replace('# two', '# the second value')}, False, 'a comment rewritten')
    check({**base, 'm': model.replace('Model of X.', 'What X costs.').replace('Runs it.', 'Runs.')}, False,
          'docstrings rewritten')
    check({**base, 'helper': '# helper\n' + helper}, False, 'a comment in the imported module')
    # The dangerous twins: code, a string that is no docstring, the imported module's code, a new model.
    check({**base, 'm': model.replace('helper.f(2)', 'helper.f(3)')}, True, 'a value changed')
    check({**base, 'm': model + '\nprint("other text")\n'}, True, 'a printed string added')
    check({**base, 'm': model.replace('"""Runs it."""\n    return', 'x = "Runs it."\n    return')}, True,
          'a docstring turned into an assigned string')
    check({**base, 'helper': helper.replace('x + 1', 'x + 2')}, True, 'the imported module computes otherwise')
    check({**base, 'm': model.replace('return helper', 'return  helper').replace('):', ') :')}, False,
          'spacing only')
    revs = {'base': {'helper': helper}, 'head': base}
    assert changed(lambda rev, name: revs[rev].get(name), 'base', 'head', 'm'), 'a model new at head did not run'
    check({**base, 'm': model.replace('def run', 'def run(:')}, True, 'a model that no longer parses')
    print('self-test ok: comments, docstrings and spacing run nothing, in the model and in a module it imports; changed '
          'code, a printed or assigned string, the imported module\'s code, a new model and one that no longer parses run')


def main(argv):
    if '--self-test' in argv:
        self_test()
        return 0
    if len(argv) != 3:
        print(__doc__)
        return 2
    base, head, model = argv
    return 0 if changed(git_read, base, head, model) else 1


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
