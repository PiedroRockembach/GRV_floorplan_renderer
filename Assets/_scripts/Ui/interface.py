import tkinter as tk
from tkinter import simpledialog, messagebox, filedialog, colorchooser
import math
import json
import os
SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
EXPORT_PATH = os.path.abspath(os.path.join(SCRIPT_DIR, "..", "..", "StreamingAssets", "room_data_file.json"))
class FurnitureGrid:
    def __init__(self, master, largura_cm, comprimento_cm, cell_size=40, cell_cm=10):
        if largura_cm % 10 < 5:
            self.largura_cm = largura_cm - (largura_cm % 10)
        else:
            self.largura_cm = largura_cm + ( 10 - (largura_cm % 10))
        if comprimento_cm % 10 < 5:
            self.comprimento_cm = comprimento_cm - (comprimento_cm % 10)
        else:
            self.comprimento_cm = comprimento_cm + ( 10 - (comprimento_cm % 10))
        
        self.master = master
        self.cell_cm = cell_cm
        self.cols = math.ceil(largura_cm / cell_cm)
        self.rows = math.ceil(comprimento_cm / cell_cm)
        self.cell_size = cell_size

        self.objects = []
        self.selected_object = None
        self.tipo_var = tk.StringVar()
        self.tipo_var.set("cama de solteiro")
        self.tipos = ["cama de solteiro", "cama de casal","bidê", "luminária", "armário", "porta"]
        self.traducoes = {
            "cama de solteiro": "singleBed",
            "cama de casal": "bed",
            "bidê":"bedside_table",
            "armário": "closet",
            "luminária": "abajour",
            "bancada": "desk",
            "porta": "door",
        }
        self.cor_atual = "#90ee90"
        self.rotation_options = {
            "cima": 0,
            "baixo": 180,
            "direita": 90,
            "esquerda": 270
        }
        self.orient_options = ["cima", "direita",  "baixo", "esquerda"]
        self.orient_index = 0
        self.orient_atual = self.orient_options[self.orient_index]
        

        # UI
        top_frame = tk.Frame(master)
        top_frame.pack()

     
        tk.Label(top_frame, text="Escolher Objeto: ").pack(side=tk.LEFT)
        self.tipo_menu = tk.OptionMenu(top_frame, self.tipo_var, *self.tipos)
        self.tipo_menu.pack(side=tk.LEFT)

        tk.Label(top_frame, text=" Editar Objeto: ").pack(side=tk.LEFT)
        tk.Button(top_frame, text="Editar altura", command=self.select_object_heigth).pack(side=tk.LEFT)
        tk.Button(top_frame, text="Girar", command=self.change_orientation).pack(side=tk.LEFT)
        tk.Button(top_frame, text="Excluir", command=self.remover_movel).pack(side=tk.LEFT)
        tk.Label(top_frame, text="                  ").pack(side=tk.LEFT)
        tk.Button(top_frame, text="Exportar", command=self.exportar).pack(side=tk.RIGHT)

        desc = f"Largura: {largura_cm}cm  Comprimento: {comprimento_cm}cm  ({self.cols}x{self.rows} células, cada célula = {cell_cm}cm)"
        tk.Label(master, text=desc, fg="gray").pack()

        self.canvas = tk.Canvas(master, width=self.cols*self.cell_size, height=self.rows*self.cell_size, bg='white')
        self.canvas.pack()
        self.draw_border()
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

    def draw_outline(self, obj):
        
        if obj["front"] is not None:
            self.canvas.delete(obj["front"])
            
        if self.orient_index == 0: #cima
            obj["front"] = self.canvas.create_line(obj["x"] * self.cell_size, obj["y"] * self.cell_size, obj["x"] * self.cell_size + obj["w"] * self.cell_size, obj["y"]  * self.cell_size, fill="red", width=2)
        
        if self.orient_index == 1: # direita
            obj["front"] = self.canvas.create_line((obj["x"] + obj["w"]) * self.cell_size, obj["y"] * self.cell_size, (obj["x"] + obj["w"]) * self.cell_size, (obj["y"] + obj["h"]) * self.cell_size, fill="red", width=2)
        
        if self.orient_index == 2: # baixo
            obj["front"] = self.canvas.create_line(obj["x"] * self.cell_size, (obj["y"] + obj["h"]) * self.cell_size, (obj["x"] + obj["w"]) * self.cell_size, (obj["y"] + obj["h"]) * self.cell_size, fill="red", width=2)
        if self.orient_index == 3: # esquerda
            obj["front"] = self.canvas.create_line(obj["x"]  * self.cell_size, obj["y"] * self.cell_size, obj["x"] * self.cell_size, (obj["y"] + obj["h"]) * self.cell_size, fill="red", width=2)

    def draw_border(self):
        self.canvas.create_rectangle(0, 0, self.cols * self.cell_size, self.cell_size, fill="#3C4043", outline='', width=2)
        self.canvas.create_rectangle(0, 0, self.cell_size, self.rows * self.cell_size, fill="#3C4043", outline='', width=2)
        self.canvas.create_rectangle(self.cell_size, self.cell_size * self.rows - self.cell_size, self.cols * self.cell_size, self.rows * self.cell_size, fill="#3C4043", outline='', width=2)
        self.canvas.create_rectangle(self.cell_size * self.cols - self.cell_size, self.cell_size, self.cols * self.cell_size, self.rows * self.cell_size, fill="#3C4043", outline='', width=2)

        
    def change_orientation(self):
        self.orient_index += 1
        if self.orient_index > 3:
            self.orient_index = 0
        
        if self.selected_object is not None:
            if self.selected_object["name"] == "porta": return
            self.selected_object["r"] = self.rotation_options[self.orient_options[self.orient_index]]
            self.draw_outline(self.selected_object)    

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

    def rectangle_area(self, x, y, w, h):
        return set((i, j) for i in range(y, y+h) for j in range(x, x+w))

    def is_border(self, c0, r0, width, height):
        """Verifica se todo o retângulo está no contorno do grid."""
        for i in range(r0, r0 + height):
            for j in range(c0, c0 + width):
                if not (i == 0 or i == self.rows-1 or j == 0 or j == self.cols-1):
                    return False
        return True
    def is_not_border(self, c0, r0, width, height):
        for i in range(r0, r0 + height):
            for j in range(c0, c0 + width):
                if (i == 0 or i == self.rows-1 or j == 0 or j == self.cols-1):
                    return False
        return True
        
        
    def calculate_offset(self, c0, r0, width, height):
        max_offset = 0
        
        for i in range(r0, r0 + height):
            for j in range(c0, c0 + width):
                cell_top = 0
                
                for obj in self.objects:
                    if (i >= obj["y"] and i < obj["y"]+obj["h"] and
                        j >= obj["x"] and j < obj["x"]+obj["w"]):
                        cell_top = max(cell_top, obj.get("offset", 0) + obj["altura"])
                if cell_top > max_offset:
                    max_offset = cell_top
        return max_offset

    def finish_rectangle(self, event):
        if not self.rect_start:
            return
        row1, col1 = self.rect_start
        row2, col2 = event.y // self.cell_size, event.x // self.cell_size
        if row1 == row2 and col1 == col2:
            if self.temp_rect:
                self.canvas.delete(self.temp_rect)
                self.temp_rect = None
            return
        r0, r1 = min(row1, row2), max(row1, row2)
        c0, c1 = min(col1, col2), max(col1, col2)
        width, height = c1 - c0 + 1, r1 - r0 + 1
        if width <= 0 or height <= 0:
            self.rect_start = None
            if self.temp_rect:
                self.canvas.delete(self.temp_rect)
                self.temp_rect = None
            return

        # Para portas, só deixa colocar no contorno do grid
        if self.tipo_var.get() == "porta" and not self.is_border(c0, r0, width, height):
            messagebox.showwarning("Porta inválida", "Portas só podem ser colocadas nas bordas do cômodo!")
            self.rect_start = None
            if self.temp_rect:
                self.canvas.delete(self.temp_rect)
                self.temp_rect = None
            return
        if self.tipo_var.get() != "porta" and self.tipo_var.get() != "janela" and not self.is_not_border(c0, r0, width, height):
            messagebox.showwarning("Local inválido","Os móveis não podem ser posicionados nas paredes do cômodo")
            self.rect_start = None
            if self.temp_rect:
                self.canvas.delete(self.temp_rect)
                self.temp_rect = None
            return
        # Pergunta altura
        altura = self.get_heigth()

        offset = self.calculate_offset(c0, r0, width, height)

        x1, y1 = c0*self.cell_size, r0*self.cell_size
        x2, y2 = (c1+1)*self.cell_size, (r1+1)*self.cell_size
        rect_id = self.canvas.create_rectangle(x1, y1, x2, y2, fill=self.cor_atual, width=2, outline="")
        
        label_id = self.canvas.create_text((x1+x2)//2, (y1+y2)//2, text=self.tipo_var.get())
        
        rotation = self.rotation_options[self.orient_options[self.orient_index]]
        if self.tipo_var.get() == "porta" or self.tipo_var.get() == "janela":
            if width > height:
                self.orient_index = 0
            elif height > width:
                self.orient_index = 3
            elif c0 == 0:
                self.orient_index = 3
            else:
                self.orient_index = 0
       
        obj = {
            "name": self.tipo_var.get(),
            "x": c0,
            "y": r0,
            "w": width ,
            "h": height,
            "cor": self.cor_atual,
            "r":  self.rotation_options[self.orient_options[self.orient_index]],
            "altura": altura,
            "offset": offset,
            "rect_id": rect_id,
            "label_id": label_id,
            "front": None
        }
        self.objects.append(obj)

        self.canvas.tag_bind(rect_id, "<Button-1>", lambda e, o=obj: self.select_object(o))
        self.select_object(obj)
        self.draw_outline(obj=obj)
        if self.temp_rect:
            self.canvas.delete(self.temp_rect)
            self.temp_rect = None
        self.rect_start = None


    def select_object(self, o):
        if o is None:
            return
        if self.selected_object is not None:
            self.canvas.itemconfig(self.selected_object["rect_id"], outline="")
        self.selected_object = o
        self.canvas.itemconfig(o["rect_id"], outline="black", width= 2)
    
    def get_heigth(self):
        altura = simpledialog.askfloat("Altura do objeto", f"Qual a altura do objeto '{self.tipo_var.get()}'? (cm)", minvalue=0.01, initialvalue=100)
        if altura is None:
            self.rect_start = None
            if self.temp_rect:
                self.canvas.delete(self.temp_rect)
                self.temp_rect = None
            return
        return altura
    def select_object_heigth(self):
        if self.selected_object is None:
            return
        self.selected_object["altura"] = self.get_heigth()
    def remover_movel(self):
       
        if self.selected_object is None:
            return
        
        self.canvas.delete(self.selected_object["rect_id"])
        self.canvas.delete(self.selected_object["label_id"])
        self.canvas.delete(self.selected_object["front"])
        self.objects.remove(self.selected_object)
        self.selected_object = None

    def exportar(self):
        
        export_data = {
            "height": (self.rows - 2)/ 10,
            "width": (self.cols - 2) / 10,
            "objects":[]
        }
        
        for obj in self.objects:
    
            new_obj = {}
            new_obj["name"] = self.traducoes.get(obj["name"])
            new_obj["z"] = obj["altura"] / 100
            new_obj["offset"] = obj["offset"] / 100
            new_obj["r"] = obj["r"]
    
            if obj["r"] == 180:
                new_obj["x"] = ((obj["x"] + (obj["w"] /2)) - 2 )/10
                new_obj["y"] = ((self.rows - obj["y"]) -1) /10
                new_obj["w"] = obj["w"] / 10
                new_obj["h"] = obj["h"] /10
            if obj["r"] == 90:
                new_obj["x"] = (obj["x"]- 1 ) / 10
                new_obj["y"] = (((self.rows - obj["y"]) - (obj["h"] /2)) - 1) /10
                new_obj["w"] = obj["h"] /10
                new_obj["h"] = obj["w"] /10
                
            if obj["r"] == 0:
                new_obj["x"] = ((obj["x"] + (obj["w"] /2))  - 1 ) /10
                new_obj["y"] = ((self.rows - obj["y"])- obj["h"] - 1) /10
                new_obj["w"] = obj["w"] / 10
                new_obj["h"] = obj["h"] /10
                if new_obj["y"] != export_data["height"]:
                    new_obj["y"] += 0.1
            if obj["r"] == 270:
                new_obj["x"] = (obj["x"] + obj["w"] - 1 ) / 10
                new_obj["y"] = (((self.rows - obj["y"]) - (obj["h"] /2)) - 1) /10
                new_obj["w"] = obj["h"] /10
                new_obj["h"] = obj["w"] /10
                if new_obj["x"] != 0:
                    new_obj["x"] -= 0.1
            
            export_data["objects"].append(new_obj)
            print(export_data)
        try:
         
            with open(EXPORT_PATH, "w") as f:
                json.dump(export_data, f, indent=4)

        except Exception as e:
            messagebox.showerror("Erro", f"Não foi possível exportar:\n{e}")

if __name__ == "__main__":
    root = tk.Tk()
    root.withdraw()
    largura_cm = simpledialog.askfloat("Tamanho do cômodo", "Largura do cômodo (cm):", minvalue=10.0, initialvalue=500.0)
    comprimento_cm = simpledialog.askfloat("Tamanho do cômodo", "Comprimento do cômodo (cm):", minvalue=10.0, initialvalue=300.0)
    root.deiconify()
    if not largura_cm:
        largura_cm = 400.0
    if not comprimento_cm:
        comprimento_cm = 300.0

    root.title("Grid de Móveis")
    app = FurnitureGrid(root, largura_cm + 20, comprimento_cm + 20, cell_size=20, cell_cm=10)
    root.mainloop()
