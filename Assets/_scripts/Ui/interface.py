import tkinter as tk
from tkinter import simpledialog, messagebox, filedialog
import json

class FurnitureGrid:
    def __init__(self, master, rows=10, cols=10, cell_size=40):
        self.master = master
        self.rows = rows
        self.cols = cols
        self.cell_size = cell_size

        self.objects = []  # List of dicts: {"tipo":..., "x":..., "y":..., "w":..., "h":...}

        # --- UI ---
        self.tipo_var = tk.StringVar()
        self.tipo_var.set("cama")  # Default

        self.tipos = ["cama", "mesa", "sofa", "armario"]

        top_frame = tk.Frame(master)
        top_frame.pack()

        tk.Label(top_frame, text="Classe do objeto:").pack(side=tk.LEFT)
        self.tipo_menu = tk.OptionMenu(top_frame, self.tipo_var, *self.tipos)
        self.tipo_menu.pack(side=tk.LEFT)
        tk.Button(top_frame, text="Exportar", command=self.exportar).pack(side=tk.LEFT)

        # --- Canvas Grid ---
        self.canvas = tk.Canvas(master, width=self.cols*self.cell_size, height=self.rows*self.cell_size, bg='white')
        self.canvas.pack()
        self.draw_grid()

        # Para desenhar retângulos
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

    def start_rectangle(self, event):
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

        # Desenha permanente
        x1, y1 = c0*self.cell_size, r0*self.cell_size
        x2, y2 = (c1+1)*self.cell_size, (r1+1)*self.cell_size
        rect_id = self.canvas.create_rectangle(x1, y1, x2, y2, fill='lightgreen', outline='green', width=2)
        label = self.canvas.create_text((x1+x2)//2, (y1+y2)//2, text=self.tipo_var.get())

        # Salva objeto
        obj = {
            "tipo": self.tipo_var.get(),
            "x": c0,
            "y": r0,
            "w": width,
            "h": height
        }
        self.objects.append(obj)

        # Limpa seleção temporária
        if self.temp_rect:
            self.canvas.delete(self.temp_rect)
            self.temp_rect = None
        self.rect_start = None

    def exportar(self):
        filename = filedialog.asksaveasfilename(defaultextension=".json", filetypes=[("JSON files","*.json")])
        if filename:
            with open(filename, "w") as f:
                json.dump(self.objects, f, indent=4)
            messagebox.showinfo("Exportar", f"Exportado para {filename}")

# --- Uso ---
if __name__ == "__main__":
    root = tk.Tk()
    root.title("Grid de Móveis")
    # Você pode pedir as dimensões com um diálogo se quiser
    app = FurnitureGrid(root, rows=10, cols=15, cell_size=40)
    root.mainloop()
