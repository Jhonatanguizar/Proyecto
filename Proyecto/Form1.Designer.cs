namespace Proyecto
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Gestion = new System.Windows.Forms.TabControl();
            this.AdminCita = new System.Windows.Forms.TabPage();
            this.btVerCitasRechazadas = new System.Windows.Forms.Button();
            this.btCitaSinConfirmar = new System.Windows.Forms.Button();
            this.btVerTodasLasCitas = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btCancelarCita = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbIdCita = new System.Windows.Forms.TextBox();
            this.btAceptarCita = new System.Windows.Forms.Button();
            this.dgvCitas = new System.Windows.Forms.DataGridView();
            this.Vercitas = new System.Windows.Forms.TabPage();
            this.lbFechaDeNacimientoPaciente = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbApellidoPaterno = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbNombrePaciente = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvUsuarioCitas = new System.Windows.Forms.DataGridView();
            this.RegCitas = new System.Windows.Forms.TabPage();
            this.Registrar = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.tbIdpediatra = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.Gestion.SuspendLayout();
            this.AdminCita.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCitas)).BeginInit();
            this.Vercitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarioCitas)).BeginInit();
            this.RegCitas.SuspendLayout();
            this.SuspendLayout();
            // 
            // Gestion
            // 
            this.Gestion.Controls.Add(this.AdminCita);
            this.Gestion.Controls.Add(this.Vercitas);
            this.Gestion.Controls.Add(this.RegCitas);
            this.Gestion.Controls.Add(this.Registrar);
            this.Gestion.Controls.Add(this.tabPage5);
            this.Gestion.Location = new System.Drawing.Point(0, 0);
            this.Gestion.Name = "Gestion";
            this.Gestion.SelectedIndex = 0;
            this.Gestion.Size = new System.Drawing.Size(1085, 501);
            this.Gestion.TabIndex = 0;
            // 
            // AdminCita
            // 
            this.AdminCita.Controls.Add(this.tbIdpediatra);
            this.AdminCita.Controls.Add(this.label4);
            this.AdminCita.Controls.Add(this.btVerCitasRechazadas);
            this.AdminCita.Controls.Add(this.btCitaSinConfirmar);
            this.AdminCita.Controls.Add(this.btVerTodasLasCitas);
            this.AdminCita.Controls.Add(this.label2);
            this.AdminCita.Controls.Add(this.btCancelarCita);
            this.AdminCita.Controls.Add(this.label1);
            this.AdminCita.Controls.Add(this.tbIdCita);
            this.AdminCita.Controls.Add(this.btAceptarCita);
            this.AdminCita.Controls.Add(this.dgvCitas);
            this.AdminCita.Location = new System.Drawing.Point(4, 25);
            this.AdminCita.Name = "AdminCita";
            this.AdminCita.Padding = new System.Windows.Forms.Padding(3);
            this.AdminCita.Size = new System.Drawing.Size(1077, 472);
            this.AdminCita.TabIndex = 0;
            this.AdminCita.Text = "Administrador";
            this.AdminCita.UseVisualStyleBackColor = true;
            // 
            // btVerCitasRechazadas
            // 
            this.btVerCitasRechazadas.Location = new System.Drawing.Point(412, 68);
            this.btVerCitasRechazadas.Name = "btVerCitasRechazadas";
            this.btVerCitasRechazadas.Size = new System.Drawing.Size(159, 23);
            this.btVerCitasRechazadas.TabIndex = 17;
            this.btVerCitasRechazadas.Text = "Ver Citas Rechazadas";
            this.btVerCitasRechazadas.UseVisualStyleBackColor = true;
            // 
            // btCitaSinConfirmar
            // 
            this.btCitaSinConfirmar.Location = new System.Drawing.Point(577, 68);
            this.btCitaSinConfirmar.Name = "btCitaSinConfirmar";
            this.btCitaSinConfirmar.Size = new System.Drawing.Size(155, 23);
            this.btCitaSinConfirmar.TabIndex = 16;
            this.btCitaSinConfirmar.Text = "Ver Citas Sin Confirmar";
            this.btCitaSinConfirmar.UseVisualStyleBackColor = true;
            // 
            // btVerTodasLasCitas
            // 
            this.btVerTodasLasCitas.Location = new System.Drawing.Point(738, 65);
            this.btVerTodasLasCitas.Name = "btVerTodasLasCitas";
            this.btVerTodasLasCitas.Size = new System.Drawing.Size(126, 28);
            this.btVerTodasLasCitas.TabIndex = 15;
            this.btVerTodasLasCitas.Text = "Ver todas la citas";
            this.btVerTodasLasCitas.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(213, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "Citas";
            // 
            // btCancelarCita
            // 
            this.btCancelarCita.Location = new System.Drawing.Point(541, 384);
            this.btCancelarCita.Name = "btCancelarCita";
            this.btCancelarCita.Size = new System.Drawing.Size(75, 23);
            this.btCancelarCita.TabIndex = 13;
            this.btCancelarCita.Text = "Cancelar";
            this.btCancelarCita.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(235, 309);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 16);
            this.label1.TabIndex = 12;
            this.label1.Text = "No. Cita";
            // 
            // tbIdCita
            // 
            this.tbIdCita.Location = new System.Drawing.Point(216, 328);
            this.tbIdCita.Name = "tbIdCita";
            this.tbIdCita.Size = new System.Drawing.Size(100, 22);
            this.tbIdCita.TabIndex = 11;
            // 
            // btAceptarCita
            // 
            this.btAceptarCita.Location = new System.Drawing.Point(644, 384);
            this.btAceptarCita.Name = "btAceptarCita";
            this.btAceptarCita.Size = new System.Drawing.Size(75, 23);
            this.btAceptarCita.TabIndex = 10;
            this.btAceptarCita.Text = "Aceptar";
            this.btAceptarCita.UseVisualStyleBackColor = true;
            // 
            // dgvCitas
            // 
            this.dgvCitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCitas.Location = new System.Drawing.Point(216, 103);
            this.dgvCitas.Name = "dgvCitas";
            this.dgvCitas.RowHeadersWidth = 51;
            this.dgvCitas.RowTemplate.Height = 24;
            this.dgvCitas.Size = new System.Drawing.Size(648, 185);
            this.dgvCitas.TabIndex = 9;
            // 
            // Vercitas
            // 
            this.Vercitas.Controls.Add(this.lbFechaDeNacimientoPaciente);
            this.Vercitas.Controls.Add(this.label5);
            this.Vercitas.Controls.Add(this.lbApellidoPaterno);
            this.Vercitas.Controls.Add(this.label3);
            this.Vercitas.Controls.Add(this.label6);
            this.Vercitas.Controls.Add(this.lbNombrePaciente);
            this.Vercitas.Controls.Add(this.label7);
            this.Vercitas.Controls.Add(this.dgvUsuarioCitas);
            this.Vercitas.Location = new System.Drawing.Point(4, 25);
            this.Vercitas.Name = "Vercitas";
            this.Vercitas.Padding = new System.Windows.Forms.Padding(3);
            this.Vercitas.Size = new System.Drawing.Size(1077, 472);
            this.Vercitas.TabIndex = 1;
            this.Vercitas.Text = "Citas";
            this.Vercitas.UseVisualStyleBackColor = true;
            // 
            // lbFechaDeNacimientoPaciente
            // 
            this.lbFechaDeNacimientoPaciente.AutoSize = true;
            this.lbFechaDeNacimientoPaciente.Location = new System.Drawing.Point(264, 91);
            this.lbFechaDeNacimientoPaciente.Name = "lbFechaDeNacimientoPaciente";
            this.lbFechaDeNacimientoPaciente.Size = new System.Drawing.Size(44, 16);
            this.lbFechaDeNacimientoPaciente.TabIndex = 23;
            this.lbFechaDeNacimientoPaciente.Text = "label6";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(79, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(138, 16);
            this.label5.TabIndex = 22;
            this.label5.Text = "Fecha de Nacimiento:";
            // 
            // lbApellidoPaterno
            // 
            this.lbApellidoPaterno.AutoSize = true;
            this.lbApellidoPaterno.Location = new System.Drawing.Point(185, 63);
            this.lbApellidoPaterno.Name = "lbApellidoPaterno";
            this.lbApellidoPaterno.Size = new System.Drawing.Size(44, 16);
            this.lbApellidoPaterno.TabIndex = 19;
            this.lbApellidoPaterno.Text = "label4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(79, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "Apellidos:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(79, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 16);
            this.label6.TabIndex = 17;
            this.label6.Text = "Nombre:";
            // 
            // lbNombrePaciente
            // 
            this.lbNombrePaciente.AutoSize = true;
            this.lbNombrePaciente.Location = new System.Drawing.Point(185, 34);
            this.lbNombrePaciente.Name = "lbNombrePaciente";
            this.lbNombrePaciente.Size = new System.Drawing.Size(44, 16);
            this.lbNombrePaciente.TabIndex = 16;
            this.lbNombrePaciente.Text = "label2";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(79, 131);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 16);
            this.label7.TabIndex = 15;
            this.label7.Text = "Proximas Citas:";
            // 
            // dgvUsuarioCitas
            // 
            this.dgvUsuarioCitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarioCitas.Location = new System.Drawing.Point(82, 165);
            this.dgvUsuarioCitas.Name = "dgvUsuarioCitas";
            this.dgvUsuarioCitas.RowHeadersWidth = 51;
            this.dgvUsuarioCitas.RowTemplate.Height = 24;
            this.dgvUsuarioCitas.Size = new System.Drawing.Size(920, 289);
            this.dgvUsuarioCitas.TabIndex = 14;
            // 
            // RegCitas
            // 
            this.RegCitas.Controls.Add(this.label10);
            this.RegCitas.Controls.Add(this.label9);
            this.RegCitas.Controls.Add(this.label8);
            this.RegCitas.Controls.Add(this.textBox3);
            this.RegCitas.Controls.Add(this.textBox2);
            this.RegCitas.Controls.Add(this.textBox1);
            this.RegCitas.Location = new System.Drawing.Point(4, 25);
            this.RegCitas.Name = "RegCitas";
            this.RegCitas.Padding = new System.Windows.Forms.Padding(3);
            this.RegCitas.Size = new System.Drawing.Size(1077, 472);
            this.RegCitas.TabIndex = 2;
            this.RegCitas.Text = "CrearCita";
            this.RegCitas.UseVisualStyleBackColor = true;
            // 
            // Registrar
            // 
            this.Registrar.Location = new System.Drawing.Point(4, 25);
            this.Registrar.Name = "Registrar";
            this.Registrar.Padding = new System.Windows.Forms.Padding(3);
            this.Registrar.Size = new System.Drawing.Size(1077, 472);
            this.Registrar.TabIndex = 3;
            this.Registrar.Text = "Registro";
            this.Registrar.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1077, 472);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "tabPage5";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(398, 309);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Id_Pediatra";
            // 
            // tbIdpediatra
            // 
            this.tbIdpediatra.Location = new System.Drawing.Point(388, 328);
            this.tbIdpediatra.Name = "tbIdpediatra";
            this.tbIdpediatra.Size = new System.Drawing.Size(100, 22);
            this.tbIdpediatra.TabIndex = 18;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(100, 112);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(250, 112);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 22);
            this.textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(401, 112);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 22);
            this.textBox3.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(97, 80);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(78, 16);
            this.label8.TabIndex = 3;
            this.label8.Text = "Id_Paciente";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(247, 80);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 16);
            this.label9.TabIndex = 4;
            this.label9.Text = "Fecha(dd/mm/yy)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(398, 80);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(52, 16);
            this.label10.TabIndex = 5;
            this.label10.Text = "Horario";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 503);
            this.Controls.Add(this.Gestion);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Gestion.ResumeLayout(false);
            this.AdminCita.ResumeLayout(false);
            this.AdminCita.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCitas)).EndInit();
            this.Vercitas.ResumeLayout(false);
            this.Vercitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarioCitas)).EndInit();
            this.RegCitas.ResumeLayout(false);
            this.RegCitas.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl Gestion;
        private System.Windows.Forms.TabPage AdminCita;
        private System.Windows.Forms.TabPage Vercitas;
        private System.Windows.Forms.TabPage RegCitas;
        private System.Windows.Forms.TabPage Registrar;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Button btVerCitasRechazadas;
        private System.Windows.Forms.Button btCitaSinConfirmar;
        private System.Windows.Forms.Button btVerTodasLasCitas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btCancelarCita;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbIdCita;
        private System.Windows.Forms.Button btAceptarCita;
        private System.Windows.Forms.DataGridView dgvCitas;
        private System.Windows.Forms.Label lbFechaDeNacimientoPaciente;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbApellidoPaterno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbNombrePaciente;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvUsuarioCitas;
        private System.Windows.Forms.TextBox tbIdpediatra;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
    }
}

