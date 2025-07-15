import tkinter as tk
from tkinter import simpledialog, messagebox, filedialog, colorchooser
import json

class FurnitureGrid:
    def __init__(self, master, rows=10, cols=10, cell_size=40):
        self.master = master
        self.rows = rows
        self.cols = cols
        self.cell_size = cell_size

        self.objects = []

        self.tipo_var = tk.StringVar()
        self.tipo_var.set("cama")
        self.tipos = ["cama", "mesa", "sofá", "armário"]
        self.cor_atual = "#90ee90"

        self.orient_var = tk.StringVar()
        self.orient_var.set("horizontal")
        self.orient_options = ["horizontal", "vertical"]

        # UI
        top_frame = tk.Frame(master)
        top_frame.pack()

        tk.Label(top_frame, text="Classe do objeto:").pack(side=tk.LEFT)
        self.tipo_menu = tk.OptionMenu(top_frame, self.tipo_var, *self.tipos)
        self.tipo_menu.pack(side=tk.LEFT)

        tk.Label(top_frame, text="Orientação:").pack(side=tk.LEFT)
        self.orient_menu = tk.OptionMenu(top_frame, self.orient_var, *self.orient_options)
        self.orient_menu.pack(side=tk.LEFT)

        tk.Button(top_frame, text="Escolher Cor", command=self.escolher_cor).pack(side=tk.LEFT)
        tk.Button(top_frame, text="Exportar", command=self.exportar).pack(side=tk.LEFT)

        self.canvas = tk.Canvas(master, width=self.cols*self.cell_size, height=self.rows*self.cell_size, bg='white')
        self.canvas.pack()
        self.draw_grid()

        self.rect_start = None
        self.temp_rect = None

        self.canvas.bind("<Button-1>", self.start_rectangle)
        self.canvas.bind("<B1-Motion>", self.update_rectangle)
        self.canvas.bind("<ButtonRelease-1>", self.finish_rectangle)

    def draw_grid(self):
        for i in range(self.rows+1):
            self.canvas.create_line(0, i*self.cell_size, self.cols*self.cell_size, i*self.cell_size, fill="gray")
        for j in range(self.cols+1):
            self.canvas.create_line(j*self.cell_size, 0, j*self.cell_size, self.rows*self.cell_size, fill="gray")

    def escolher_cor(self):
        cor = colorchooser.askcolor(title="Escolha a cor do móvel", color=self.cor_atual)
        if cor[1]:
            self.cor_atual = cor[1]

    def start_rectangle(self, event):
        overlapping = self.canvas.find_overlapping(event.x, event.y, event.x, event.y)
        for obj in self.objects:
            if obj["rect_id"] in overlapping:
                return
        row, col = event.y // self.cell_size, event.x // self.cell_size
        self.rect_start = (row, col)
        if self.temp_rect:
            self.canvas.delete(self.temp_rect)
            self.temp_rect = None

    def update_rectangle(self, event):
        if not self.rect_start:
            return
        row1, col1 = self.rect_start
        row2, col2 = event.y // self.cell_size, event.x // self.cell_size

        x1, y1 = min(col1, col2)*self.cell_size, min(row1, row2)*self.cell_size
        x2, y2 = (max(col1, col2)+1)*self.cell_size, (max(row1, row2)+1)*self.cell_size

        if self.temp_rect:
            self.canvas.delete(self.temp_rect)
        self.temp_rect = self.canvas.create_rectangle(x1, y1, x2, y2, outline='blue', width=2, dash=(4,2))

    def finish_rectangle(self, event):
        if not self.rect_start:
            return
        row1, col1 = self.rect_start
        row2, col2 = event.y // self.cell_size, event.x // self.cell_size

        r0, r1 = min(row1, row2), max(row1, row2)
        c0, c1 = min(col1, col2), max(col1, col2)
        width, height = c1 - c0 + 1, r1 - r0 + 1

        # Não cria móveis de tamanho 0
        if width <= 0 or height <= 0:
            self.rect_start = None
            if self.temp_rect:
                self.canvas.delete(self.temp_rect)
                self.temp_rect = None
            return

        x1, y1 = c0*self.cell_size, r0*self.cell_size
        x2, y2 = (c1+1)*self.cell_size, (r1+1)*self.cell_size
        rect_id = self.canvas.create_rectangle(x1, y1, x2, y2, fill=self.cor_atual, outline='green', width=2)
        label_id = self.canvas.create_text((x1+x2)//2, (y1+y2)//2, text=self.tipo_var.get())

        obj = {
            "tipo": self.tipo_var.get(),
            "x": c0,
            "y": r0,
            "w": width,
            "h": height,
            "cor": self.cor_atual,
            "orientacao": self.orient_var.get(),
            "rect_id": rect_id,
            "label_id": label_id
        }
        self.objects.append(obj)

        self.canvas.tag_bind(rect_id, "<Button-3>", lambda e, o=obj: self.remover_movel(o))
        self.canvas.tag_bind(label_id, "<Button-3>", lambda e, o=obj: self.remover_movel(o))
        self.canvas.tag_bind(rect_id, "<Double-Button-1>", lambda e, o=obj: self.editar_movel(o))
        self.canvas.tag_bind(label_id, "<Double-Button-1>", lambda e, o=obj: self.editar_movel(o))

        if self.temp_rect:
            self.canvas.delete(self.temp_rect)
            self.temp_rect = None
        self.rect_start = None

    def remover_movel(self, obj):
        if messagebox.askyesno("Remover móvel", f"Remover '{obj['tipo']}'?"):
            self.canvas.delete(obj["rect_id"])
            self.canvas.delete(obj["label_id"])
            self.objects.remove(obj)

    def editar_movel(self, obj):
        cor_nova = colorchooser.askcolor(title="Nova cor para o móvel", color=obj["cor"])
        if cor_nova[1]:
            obj["cor"] = cor_nova[1]
            self.canvas.itemconfig(obj["rect_id"], fill=obj["cor"])

    def exportar(self):
        export_data = [
            {k: obj[k] for k in ("tipo", "x", "y", "w", "h", "cor", "orientacao")}
            for obj in self.objects
        ]
        filename = filedialog.asksaveasfilename(defaultextension=".json", filetypes=[("JSON files","*.json")])
        if filename:
            with open(filename, "w") as f:
                json.dump(export_data, f, indent=4)
            messagebox.showinfo("Exportar", f"Exportado para {filename}")

if __name__ == "__main__":
    root = tk.Tk()
    root.title("Grid de Móveis")
    app = FurnitureGrid(root, rows=10, cols=15, cell_size=40)
    root.mainloop()
