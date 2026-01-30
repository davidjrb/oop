
def main():

    a = [10, 20]
    b = a
    c = a.copy()
    print("a:", a)
    print("b:", b)
    print("c:", c)

    print("==============================")

    a = [1, 2]
    print("a:", a)
    print("b:", b)
    print("c:", c)

    print("==============================")

    a = [10, 20]
    b = a          # alias
    c = a.copy()   # shallow copy
    b.append(30)
    print("a:", a)
    print("b:", b)
    print("c:", c, "(copy didn't change)")

if __name__ == "__main__":
    main()
